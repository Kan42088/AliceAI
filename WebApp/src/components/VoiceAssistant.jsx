import { useCallback, useEffect, useRef, useState } from 'react'

const defaultSettings = {
  provider: 'browser',
  openAiKey: '',
  customEndpoint: '',
  customApiKey: '',
  autoSpeakReply: true,
  openAiModel: 'gpt-4o-mini', // Model giá rẻ nhất
  systemPrompt: 'Bạn là trợ lý AI nói tiếng Việt tự nhiên, trả lời ngắn gọn và dễ hiểu.',
}

const loadSettings = () => {
  try {
    const raw = localStorage.getItem('aliceai-web-settings')
    return raw ? { ...defaultSettings, ...JSON.parse(raw) } : defaultSettings
  } catch (error) {
    console.warn('Cannot load settings', error)
    return defaultSettings
  }
}

const saveSettings = (settings) => {
  localStorage.setItem('aliceai-web-settings', JSON.stringify(settings))
}

const SpeechRecognition =
  typeof window !== 'undefined'
    ? window.SpeechRecognition || window.webkitSpeechRecognition
    : null

// Detect browser
const isSafari = typeof window !== 'undefined' && /^((?!chrome|android).)*safari/i.test(navigator.userAgent)
const isChrome = typeof window !== 'undefined' && /chrome/i.test(navigator.userAgent) && !/edg/i.test(navigator.userAgent)
const isEdge = typeof window !== 'undefined' && /edg/i.test(navigator.userAgent)
const supportsSpeechRecognition = SpeechRecognition !== null

const providerOptions = [
  { 
    value: 'browser', 
    label: `Web Speech API ${supportsSpeechRecognition ? '(offline, miễn phí)' : '(không hỗ trợ trên trình duyệt này)'}`,
    disabled: !supportsSpeechRecognition
  },
  { value: 'custom', label: 'Custom Endpoint (REST, chờ phát triển)' },
]

// Danh sách các model OpenAI với thông tin giá cả
const openAiModelOptions = [
  { 
    value: 'gpt-4o-mini', 
    label: 'GPT-4o Mini ($0.15/1M input, $0.60/1M output) - Hỗ trợ Vision & PDF - Giá rẻ nhất',
    supportsVision: true,
    supportsFileUpload: true
  },
  { 
    value: 'gpt-3.5-turbo', 
    label: 'GPT-3.5 Turbo ($0.50/1M input, $1.50/1M output) - Không hỗ trợ Vision & PDF',
    supportsVision: false,
    supportsFileUpload: false
  },
  { 
    value: 'gpt-4o', 
    label: 'GPT-4o ($2.50/1M input, $10/1M output) - Hỗ trợ Vision & PDF - Mạnh nhất',
    supportsVision: true,
    supportsFileUpload: true
  },
]

function VoiceAssistant() {
  const [messages, setMessages] = useState([])
  const [isListening, setIsListening] = useState(false)
  const [isProcessing, setIsProcessing] = useState(false)
  const [statusMessage, setStatusMessage] = useState('')
  const [inputMode, setInputMode] = useState('listen') // 'listen' hoặc 'chat'
  const [attachedFile, setAttachedFile] = useState(null)
  const [attachedFileText, setAttachedFileText] = useState('')
  const [attachedFileId, setAttachedFileId] = useState(null) // File ID từ OpenAI cho PDF
  const [attachedImage, setAttachedImage] = useState(null)
  const [attachedImageDataUrl, setAttachedImageDataUrl] = useState('')
  const [showOpenAiKeyTail, setShowOpenAiKeyTail] = useState(false)
  const [settings, setSettings] = useState(loadSettings)
  const [isSettingsOpen, setIsSettingsOpen] = useState(false)
  const [manualInput, setManualInput] = useState('')
  const recognitionRef = useRef(null)
  const mediaRecorderRef = useRef(null)
  const recordedChunksRef = useRef([])
  const statusTimeoutRef = useRef(null)

  const showStatus = useCallback((message) => {
    if (statusTimeoutRef.current) {
      clearTimeout(statusTimeoutRef.current)
    }
    setStatusMessage(message)
    statusTimeoutRef.current = setTimeout(() => {
      setStatusMessage('')
    }, 5000)
  }, [])

  useEffect(() => () => {
    if (statusTimeoutRef.current) {
      clearTimeout(statusTimeoutRef.current)
    }
  }, [])

  // Auto-switch to custom if browser doesn't support Speech Recognition on mount
  useEffect(() => {
    const loadedSettings = loadSettings()
    if (loadedSettings.provider === 'browser' && !supportsSpeechRecognition) {
      const newSettings = { ...loadedSettings, provider: 'custom' }
      setSettings(newSettings)
      showStatus('Trình duyệt không hỗ trợ Web Speech API. Đã chuyển sang Custom Endpoint.')
    }

    // Load voices khi component mount để có sẵn sau này
    if ('speechSynthesis' in window) {
      const voices = speechSynthesis.getVoices()
      if (voices.length === 0) {
        // Trigger voiceschanged event
        speechSynthesis.onvoiceschanged = () => {
          const updatedVoices = speechSynthesis.getVoices()
          console.log('📢 Đã load', updatedVoices.length, 'giọng nói khi mount')
          const vnVoices = updatedVoices.filter(v => 
            v.lang.toLowerCase().startsWith('vi') || 
            v.lang.toLowerCase().includes('vietnamese')
          )
          if (vnVoices.length > 0) {
            console.log('✅ Tìm thấy giọng tiếng Việt:', vnVoices.map(v => v.name))
          } else {
            console.warn('⚠️ Không tìm thấy giọng tiếng Việt. Cần cài đặt giọng tiếng Việt trên hệ thống.')
          }
          speechSynthesis.onvoiceschanged = null
        }
      } else {
        const vnVoices = voices.filter(v => 
          v.lang.toLowerCase().startsWith('vi') || 
          v.lang.toLowerCase().includes('vietnamese')
        )
        if (vnVoices.length > 0) {
          console.log('✅ Tìm thấy giọng tiếng Việt:', vnVoices.map(v => v.name))
        } else {
          console.warn('⚠️ Không tìm thấy giọng tiếng Việt trong', voices.length, 'giọng. Cần cài đặt giọng tiếng Việt.')
        }
      }
    }
  }, [])

  // Save settings when they change
  useEffect(() => {
    saveSettings(settings)
  }, [settings])

  const appendMessage = (role, content, extra = {}) => {
    setMessages((prev) => [
      ...prev,
      {
        id: crypto.randomUUID(),
        role,
        content,
        timestamp: new Date().toISOString(),
        ...extra,
      },
    ])
  }

  const uploadFileToOpenAI = async (file, apiKey) => {
    const key = apiKey || settings.openAiKey || import.meta.env.VITE_OPENAI_API_KEY
    if (!key) {
      throw new Error('Chưa cấu hình OpenAI API key')
    }

    const formData = new FormData()
    formData.append('file', file)
    formData.append('purpose', 'assistants')

    const response = await fetch('https://api.openai.com/v1/files', {
      method: 'POST',
      headers: {
        Authorization: `Bearer ${key}`,
      },
      body: formData,
    })

    if (!response.ok) {
      const errorBody = await response.text()
      let errorMessage = `Upload file lỗi: ${response.status}`
      try {
        const parsed = JSON.parse(errorBody)
        errorMessage = parsed.error?.message || errorMessage
      } catch {
        errorMessage = errorBody
      }
      throw new Error(errorMessage)
    }

    const data = await response.json()
    return data.id // Trả về file_id
  }

  const handleFileChange = async (event) => {
    const file = event.target.files?.[0]
    if (!file) {
      setAttachedFile(null)
      setAttachedFileText('')
      setAttachedFileId(null)
      return
    }

    setAttachedFile({
      name: file.name,
      size: file.size,
      type: file.type,
    })

    // Nếu là PDF, upload lên OpenAI
    if (file.type === 'application/pdf' || file.name.toLowerCase().endsWith('.pdf')) {
      try {
        showStatus('Đang upload PDF lên OpenAI...')
        const fileId = await uploadFileToOpenAI(file, settings.openAiKey)
        setAttachedFileId(fileId)
        setAttachedFileText('') // Clear text vì dùng file_id
        showStatus(`Đã upload PDF: ${file.name}`)
      } catch (error) {
        console.error('Lỗi upload PDF:', error)
        showStatus(`Lỗi upload PDF: ${error.message}`)
        setAttachedFile(null)
        setAttachedFileId(null)
      }
    } else {
      // File text: đọc như cũ
      setAttachedFileId(null) // Clear file_id
      const reader = new FileReader()
      reader.onload = () => {
        const text = typeof reader.result === 'string' ? reader.result : ''
        setAttachedFileText(text)
        showStatus(`Đã tải file: ${file.name}`)
      }
      reader.onerror = () => {
        showStatus('Không thể đọc nội dung file')
        setAttachedFileText('')
      }
      reader.readAsText(file)
    }
  }

  const clearAttachedFile = () => {
    setAttachedFile(null)
    setAttachedFileText('')
    setAttachedFileId(null)
  }

  const handleImageChange = (event) => {
    const file = event.target.files?.[0]
    if (!file) {
      setAttachedImage(null)
      setAttachedImageDataUrl('')
      return
    }

    setAttachedImage({
      name: file.name,
      size: file.size,
      type: file.type,
    })

    const reader = new FileReader()
    reader.onload = () => {
      const result = typeof reader.result === 'string' ? reader.result : ''
      // result là data URL: data:image/png;base64,...
      setAttachedImageDataUrl(result)
      showStatus(`Đã tải ảnh: ${file.name}`)
    }
    reader.onerror = () => {
      showStatus('Không thể đọc dữ liệu ảnh')
      setAttachedImageDataUrl('')
    }
    reader.readAsDataURL(file)
  }

  const clearAttachedImage = () => {
    setAttachedImage(null)
    setAttachedImageDataUrl('')
  }

  const handleFinalTranscript = async (text) => {
    if (!text) return
    const extra = {}
    if (attachedImageDataUrl) {
      extra.imageDataUrl = attachedImageDataUrl
    }
    if (attachedFile) {
      extra.fileName = attachedFile.name
    }
    appendMessage('user', text, extra)
    showStatus('Đang gửi tới ChatGPT...')
    setIsProcessing(true)

    try {
      const reply = await callOpenAI(text, settings.openAiKey, attachedFileText, attachedImageDataUrl, settings.openAiModel, attachedFileId, settings.systemPrompt)
      appendMessage('assistant', reply)
      if (settings.autoSpeakReply) {
        speak(reply)
        showStatus('Đã nhận phản hồi từ AI và đang đọc...')
      } else {
        showStatus('Đã nhận phản hồi từ AI. Bạn có thể nghe lại trong lịch sử.')
      }
    } catch (error) {
      console.error('Lỗi trong handleFinalTranscript:', error)
      showStatus(error.message)
      appendMessage('system', 'Không thể kết nối được đến trung tâm dữ liệu A I')
      
      // Đọc cả lỗi nếu có
      if ('speechSynthesis' in window && error.message) {
        const errorUtterance = new SpeechSynthesisUtterance('Không thể kết nối được đến trung tâm dữ liệu A I')
        errorUtterance.lang = 'vi-VN'
        speechSynthesis.speak(errorUtterance)
      }
    } finally {
      setIsProcessing(false)
    }
  }

  const startBrowserRecognition = () => {
    if (!SpeechRecognition) {
      showStatus('Trình duyệt không hỗ trợ Web Speech API. Safari không hỗ trợ tính năng này. Vui lòng dùng Chrome/Edge hoặc Custom Endpoint.')
      appendMessage('system', 'Trình duyệt không hỗ trợ Web Speech Recognition API. Safari không hỗ trợ. Vui lòng dùng Chrome/Edge hoặc chuyển sang Custom Endpoint')
      return
    }

    const recognition = new SpeechRecognition()
    recognition.lang = 'vi-VN'
    recognition.interimResults = true
    recognition.continuous = false

    recognition.onstart = () => {
      setIsListening(true)
      showStatus('Đang nghe (Web Speech API)...')
    }

    recognition.onerror = (event) => {
      showStatus(`Không thể nhận diện giọng nói: ${event.error}`)
      setIsListening(false)
    }

    recognition.onresult = (event) => {
      for (let i = event.resultIndex; i < event.results.length; i += 1) {
        const transcript = event.results[i][0].transcript.trim()
        if (event.results[i].isFinal) {
          recognition.stop()
          setIsListening(false)
          handleFinalTranscript(transcript)
        } else {
          showStatus(`Đang nghe... ${transcript}`)
        }
      }
    }

    recognition.onend = () => {
      setIsListening(false)
    }

    recognition.start()
    recognitionRef.current = recognition
  }

  const startCustomRecording = async () => {
    if (!navigator.mediaDevices?.getUserMedia) {
      showStatus('Trình duyệt không hỗ trợ getUserMedia')
      return
    }

    try {
      const stream = await navigator.mediaDevices.getUserMedia({ audio: true })
      const recorder = new MediaRecorder(stream)
      mediaRecorderRef.current = recorder
      recordedChunksRef.current = []

      recorder.ondataavailable = (event) => {
        if (event.data && event.data.size > 0) {
          recordedChunksRef.current.push(event.data)
        }
      }

      recorder.onstop = async () => {
        setIsListening(false)
        const blob = new Blob(recordedChunksRef.current, { type: 'audio/webm' })
        await transcribeViaCustomEndpoint(blob)
        stream.getTracks().forEach((track) => track.stop())
      }

      recorder.start()
      setIsListening(true)
      showStatus('Đang ghi âm (Custom endpoint)...')
    } catch (error) {
      console.error(error)
      showStatus(`Không thể truy cập microphone: ${error.message}`)
    }
  }

  const stopListening = () => {
    if (settings.provider === 'browser' && recognitionRef.current) {
      recognitionRef.current.stop()
    }
    if (settings.provider === 'custom' && mediaRecorderRef.current) {
      mediaRecorderRef.current.stop()
    }
    setIsListening(false)
  }

  const startListening = () => {
    if (settings.provider === 'browser') {
      startBrowserRecognition()
    } else if (settings.provider === 'custom') {
      if (!settings.customEndpoint) {
        showStatus('Cần cấu hình Custom Endpoint trước khi ghi âm')
        return
      }
      startCustomRecording()
    }
  }

  const transcribeViaCustomEndpoint = async (blob) => {
    try {
      showStatus('Đang gửi audio tới custom endpoint...')
      setIsProcessing(true)

      const buffer = await blob.arrayBuffer()
      const base64 = btoa(String.fromCharCode(...new Uint8Array(buffer)))

      const body = {
        audio: base64,
        format: 'webm',
        sampleRate: 48000,
        language: 'vi-VN',
      }

      const headers = {
        'Content-Type': 'application/json',
      }

      if (settings.customApiKey) {
        headers.Authorization = `Bearer ${settings.customApiKey}`
      }

      const response = await fetch(settings.customEndpoint, {
        method: 'POST',
        headers,
        body: JSON.stringify(body),
      })

      if (!response.ok) {
        const errorBody = await response.text()
        throw new Error(`Custom endpoint lỗi: ${response.status} - ${errorBody}`)
      }

      const data = await response.json()
      const transcript = data.text || data.transcript
      if (!transcript) {
        throw new Error('Custom endpoint không trả về trường text/transcript')
      }

      await handleFinalTranscript(transcript)
    } catch (error) {
      console.error(error)
      showStatus(error.message)
      appendMessage('system', `${error.message}`)
    } finally {
      setIsProcessing(false)
    }
  }

  const callOpenAI = async (text, apiKey, fileContext, imageDataUrl, model = 'gpt-4o-mini', fileId = null, systemPrompt = null) => {
    const key = apiKey || import.meta.env.VITE_OPENAI_API_KEY
    if (!key) {
      throw new Error('Chưa cấu hình OpenAI API key')
    }

    const modelInfo = openAiModelOptions.find(m => m.value === model)

    // Kiểm tra nếu có ảnh nhưng model không hỗ trợ vision
    if (imageDataUrl) {
      if (!modelInfo || !modelInfo.supportsVision) {
        // Tự động chuyển sang model hỗ trợ vision nếu model hiện tại không hỗ trợ
        model = 'gpt-4o-mini'
        showStatus('⚠️ Model đã chọn không hỗ trợ Vision. Đã tự động chuyển sang GPT-4o Mini.')
      }
    }

    // Kiểm tra nếu có file_id nhưng model không hỗ trợ file upload
    if (fileId) {
      if (!modelInfo || !modelInfo.supportsFileUpload) {
        // Tự động chuyển sang model hỗ trợ file upload
        model = 'gpt-4o-mini'
        showStatus('⚠️ Model đã chọn không hỗ trợ PDF upload. Đã tự động chuyển sang GPT-4o Mini.')
      }
    }

    const messages = []

    messages.push({
      role: 'system',
      content: systemPrompt || 'Bạn là trợ lý AI nói tiếng Việt tự nhiên, trả lời ngắn gọn và dễ hiểu.',
    })

    // Tạo user message với text, file và/hoặc image
    const userContent = []
    
    // Thêm text nếu có
    if (text && text.trim()) {
      userContent.push({
        type: 'text',
        text,
      })
    } else if (fileId && !imageDataUrl) {
      userContent.push({
        type: 'text',
        text: 'Phân tích nội dung của file này và giải thích bằng tiếng Việt dễ hiểu.',
      })
    } else if (imageDataUrl && !fileId) {
      userContent.push({
        type: 'text',
        text: 'Phân tích nội dung của bức ảnh này và giải thích bằng tiếng Việt dễ hiểu.',
      })
    } else if (fileId && imageDataUrl) {
      userContent.push({
        type: 'text',
        text: 'Phân tích nội dung của file và ảnh này và giải thích bằng tiếng Việt dễ hiểu.',
      })
    }

    // Thêm file_id nếu có (PDF)
    if (fileId) {
      userContent.push({
        type: 'file',
        file_id: fileId,
      })
    }

    // Thêm image nếu có
    if (imageDataUrl) {
      userContent.push({
        type: 'image_url',
        image_url: {
          url: imageDataUrl,
        },
      })
    }

    // Thêm file text context nếu có (cho file text không phải PDF)
    if (!fileId && fileContext && fileContext.trim()) {
      messages.push({
        role: 'system',
        content: `Dưới đây là nội dung file người dùng cung cấp. Hãy sử dụng nó để trả lời nếu liên quan. Nếu không liên quan, có thể bỏ qua:\n\n${fileContext.slice(
          0,
          4000,
          )}`,
      })
    }

    // Thêm user message
    if (userContent.length > 0) {
      messages.push({
        role: 'user',
        content: userContent.length === 1 && userContent[0].type === 'text' 
          ? userContent[0].text 
          : userContent,
      })
    } else {
      messages.push({ role: 'user', content: text || '' })
    }

    const response = await fetch('https://api.openai.com/v1/chat/completions', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${key}`,
      },
      body: JSON.stringify({
        model, // Sử dụng model từ settings
        messages,
        temperature: 0.7,
        max_tokens: 500,
      }),
    })

    if (!response.ok) {
      const errorBody = await response.text()
      let friendlyMessage = `OpenAI API lỗi: ${response.status}`
      try {
        const parsed = JSON.parse(errorBody)
        friendlyMessage = parsed.error?.message || friendlyMessage
      } catch {
        friendlyMessage = errorBody
      }
      throw new Error(friendlyMessage)
    }

    const data = await response.json()
    return data.choices?.[0]?.message?.content?.trim() ?? 'Xin lỗi, tôi chưa có câu trả lời.'
  }

  const speak = (text) => {
    if (!('speechSynthesis' in window)) {
      console.warn('Trình duyệt không hỗ trợ Web Speech Synthesis')
      appendMessage('system', 'Trình duyệt không hỗ trợ Text-to-Speech')
      return
    }

    try {
      // Dừng bất kỳ giọng nói nào đang phát
      speechSynthesis.cancel()

      const utterance = new SpeechSynthesisUtterance(text)
      utterance.lang = 'vi-VN'
      utterance.rate = 1
      utterance.volume = 1
      utterance.pitch = 1

      utterance.onstart = () => {
        console.log('Đã bắt đầu phát âm:', text)
        showStatus('Đang phát âm...')
      }

      utterance.onend = () => {
        console.log('Đã phát xong')
        showStatus('Hoàn thành')
      }

      utterance.onerror = (event) => {
        console.error('Lỗi phát âm:', event.error)
        appendMessage('system', `Lỗi phát âm: ${event.error}`)
        showStatus(`Lỗi phát âm: ${event.error}`)
      }

      // Hàm để chọn và phát giọng nói
      const selectAndSpeak = (voicesToUse) => {
        if (!voicesToUse || voicesToUse.length === 0) {
          console.warn('Không tìm thấy giọng nói nào')
          speechSynthesis.speak(utterance)
          return
        }

        // Tìm giọng tiếng Việt (ưu tiên)
        const vietnameseVoice = voicesToUse.find(voice => 
          voice.lang.toLowerCase().startsWith('vi') || 
          voice.lang.toLowerCase() === 'vi-vn' ||
          voice.lang.toLowerCase().includes('vietnamese') ||
          voice.name.toLowerCase().includes('vietnamese') ||
          voice.name.toLowerCase().includes('việt')
        )
        
        if (vietnameseVoice) {
          utterance.voice = vietnameseVoice
          console.log('✅ Sử dụng giọng tiếng Việt:', vietnameseVoice.name, '-', vietnameseVoice.lang)
          speechSynthesis.speak(utterance)
        } else {
          // Fallback: Thử các ngôn ngữ gần với tiếng Việt (tiếng Trung, tiếng Thái...)
          const asianVoices = voicesToUse.filter(voice => 
            voice.lang.toLowerCase().includes('zh') || 
            voice.lang.toLowerCase().includes('th') ||
            voice.lang.toLowerCase().includes('ja')
          )
          
          if (asianVoices.length > 0) {
            utterance.voice = asianVoices[0]
            console.warn('Không tìm thấy giọng tiếng Việt, dùng giọng châu Á:', asianVoices[0].name)
            speechSynthesis.speak(utterance)
          } else {
            // Cuối cùng: dùng giọng mặc định nhưng cảnh báo
            console.warn('Không tìm thấy giọng tiếng Việt, dùng giọng mặc định (có thể là tiếng Anh)')
            appendMessage('system', 'Không tìm thấy giọng tiếng Việt. Đang dùng giọng mặc định (có thể là tiếng Anh). Vui lòng cài giọng tiếng Việt trên hệ thống.')
            speechSynthesis.speak(utterance)
          }
        }
      }

      // Lấy danh sách giọng nói
      let voices = speechSynthesis.getVoices()
      
      // Debug: Log tất cả giọng nói có sẵn
      if (voices.length > 0) {
        console.log('📢 Các giọng nói có sẵn:', voices.map(v => `${v.name} (${v.lang})`))
      }

      // Đợi voices load nếu chưa có
      if (voices.length === 0) {
        console.log('Đang đợi voices load...')
        speechSynthesis.onvoiceschanged = () => {
          const updatedVoices = speechSynthesis.getVoices()
          console.log('📢 Voices đã load:', updatedVoices.length, 'giọng')
          selectAndSpeak(updatedVoices)
          // Remove event listener sau khi dùng
          speechSynthesis.onvoiceschanged = null
        }
      } else {
        selectAndSpeak(voices)
      }
    } catch (error) {
      console.error('Lỗi khi phát âm:', error)
      appendMessage('system', `Lỗi phát âm: ${error.message}`)
      showStatus(`Lỗi phát âm: ${error.message}`)
    }
  }

  const handleProviderChange = (value) => {
    setSettings((prev) => ({ ...prev, provider: value }))
  }

  const handleManualSubmit = async () => {
    if (!manualInput.trim()) return
    const text = manualInput.trim()
    setManualInput('')
    // Gửi message user, kèm ảnh/file nếu có
    const extra = {}
    if (attachedImageDataUrl) {
      extra.imageDataUrl = attachedImageDataUrl
    }
    if (attachedFile) {
      extra.fileName = attachedFile.name
    }
    appendMessage('user', text, extra)

    showStatus('Đang gửi tới ChatGPT...')
    setIsProcessing(true)

    try {
      const reply = await callOpenAI(text, settings.openAiKey, attachedFileText, attachedImageDataUrl, settings.openAiModel, attachedFileId, settings.systemPrompt)
      appendMessage('assistant', reply)
      if (settings.autoSpeakReply) {
        speak(reply)
        showStatus('Đã nhận phản hồi từ AI và đang đọc...')
      } else {
        showStatus('Đã nhận phản hồi từ AI. Bạn có thể nghe lại trong lịch sử.')
      }
    } catch (error) {
      console.error('Lỗi trong handleManualSubmit:', error)
      showStatus(error.message)
      appendMessage('system', 'Không thể kết nối được đến trung tâm dữ liệu A I')

      // Đọc cả lỗi nếu có (giống với luồng STT)
      if ('speechSynthesis' in window && error.message) {
        const errorUtterance = new SpeechSynthesisUtterance(
          'Không thể kết nối được đến trung tâm dữ liệu A I',
        )
        errorUtterance.lang = 'vi-VN'
        speechSynthesis.speak(errorUtterance)
      }
    } finally {
      setIsProcessing(false)
      // Sau khi gửi xong thì clear ảnh, tránh dùng lại cho câu sau
      clearAttachedImage()
    }
  }

  // Test TTS button
  const handleTestTTS = () => {
    const testText = 'Xin chào, tôi là Alice A I. Đây là thử nghiệm phát âm.'
    speak(testText)
    appendMessage('system', 'Đang thử nghiệm phát âm...')
  }

  const handleSpeakMessage = (text) => {
    speak(text)
  }

  const handleToggleListening = () => {
    if (isListening) {
      stopListening()
    } else if (!isProcessing) {
      startListening()
    }
  }

  return (
    <div className="voice-assistant">
      {statusMessage && (
        <div className="status-toast">
          {statusMessage}
        </div>
      )}
      <div className="chat-card">
        <div className="chat-header">
          <div>
            <h2>Alice AI - Lịch sử hội thoại</h2>
          </div>
          <div className="header-actions">
            <button className="ghost-btn" onClick={() => setMessages([])} disabled={isProcessing}>
              🧹 Xoá hội thoại
            </button>
            <button className="settings-trigger" onClick={() => setIsSettingsOpen(true)}>
              ⚙️ Cấu hình STT/TTS
            </button>
          </div>
        </div>

        {messages.length === 0 ? (
          <div className="empty-state-card">
            <p>Chưa có cuộc hội thoại nào.</p>
            <p className="hint">Bấm 🎤 để bắt đầu hoặc nhập tay rồi gửi.</p>
          </div>
        ) : (
          <div className="messages-panel">
            <ul>
              {messages.map((msg) => (
                <li key={msg.id} className={`msg msg-${msg.role}`}>
                  <div className="msg-meta">
                    <span>{msg.role === 'user' ? '👤 Bạn' : msg.role === 'assistant' ? '🤖 AI' : 'ℹ️ Hệ thống'}</span>
                    <time>{new Date(msg.timestamp).toLocaleTimeString()}</time>
                  </div>
                  <div className="msg-body">
                    <p>{msg.content}</p>
                    {msg.fileName && (
                      <div className="msg-file">
                        <span className="msg-file-icon">📄</span>
                        <span className="msg-file-name" title={msg.fileName}>
                          {msg.fileName}
                        </span>
                      </div>
                    )}
                    {msg.imageDataUrl && (
                      <div className="msg-image">
                        <img src={msg.imageDataUrl} alt="Ảnh người dùng đính kèm" />
                      </div>
                    )}
                    <button
                      className="speak-btn"
                      type="button"
                      onClick={() => handleSpeakMessage(msg.content)}
                      title="Đọc lại nội dung này"
                    >
                      🔊
                    </button>
                  </div>
                </li>
              ))}
            </ul>
          </div>
        )}

        <div className="composer">
          <div className="mode-toggle-wrapper">
            <button
              className="mode-toggle-btn"
              onClick={() => setInputMode(inputMode === 'listen' ? 'chat' : 'listen')}
              title={inputMode === 'listen' ? 'Chuyển sang chế độ nhập text' : 'Chuyển sang chế độ nghe'}
            >
              {inputMode === 'listen' ? '⌨️' : '🎤'}
            </button>
          </div>

          <div className="attachments-row">
            <div className="file-input-group">
              <label className="file-label">
                📎 Đính kèm file
                <input
                  type="file"
                  accept=".txt,.md,.json,.csv,.log,.pdf"
                  onChange={handleFileChange}
                />
              </label>
              {attachedFile && (
                <div className="file-chip">
                  <span title={attachedFile.name}>{attachedFile.name}</span>
                  <button type="button" onClick={clearAttachedFile}>
                    ✖
                  </button>
                </div>
              )}
              <label className="file-label">
                🖼️ Đính kèm ảnh
                <input
                  type="file"
                  accept="image/*"
                  onChange={handleImageChange}
                />
              </label>
              {attachedImage && (
                <div className="file-chip">
                  <span title={attachedImage.name}>{attachedImage.name}</span>
                  <button type="button" onClick={clearAttachedImage}>
                    ✖
                  </button>
                </div>
              )}
            </div>
          </div>

          {inputMode === 'listen' ? (
            <div className="buttons">
              <button
                className={`primary-button ${isListening ? 'listening' : ''}`}
                onClick={handleToggleListening}
                disabled={isProcessing && !isListening}
              >
                {isListening ? '⏹ Dừng nghe' : '🎤 Bắt đầu nghe'}
              </button>
            </div>
          ) : (
            <div className="manual-input">
              <textarea
                value={manualInput}
                onChange={(e) => setManualInput(e.target.value)}
                placeholder="Nhập câu hỏi thay vì nói..."
              />
              <div className="manual-actions">
                <button onClick={handleManualSubmit} disabled={!manualInput.trim() || isProcessing}>
                  Gửi thủ công
                </button>
              </div>
            </div>
          )}
        </div>
      </div>

      {isSettingsOpen && (
        <div className="modal-overlay" onClick={() => setIsSettingsOpen(false)}>
          <div className="settings-modal" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <div>
                <h2>Cấu hình STT/TTS</h2>
                <p>Thiết lập phương thức nhận diện & OpenAI API key</p>
              </div>
              <button className="close-btn" onClick={() => setIsSettingsOpen(false)}>
                ✖
              </button>
            </div>

            <div className="settings-content">
              {/* Browser compatibility warning */}
              {isSafari && !supportsSpeechRecognition && (
                <div className="browser-warning">
                  <strong>⚠️ Safari không hỗ trợ Web Speech Recognition API</strong>
                  <p>
                    Safari không hỗ trợ tính năng nhận diện giọng nói. Vui lòng:
                  </p>
                  <ul>
                    <li>Sử dụng <strong>Chrome</strong> hoặc <strong>Edge</strong> để dùng Web Speech API (miễn phí)</li>
                    <li>Hoặc dùng <strong>Custom Endpoint</strong> với backend hỗ trợ STT (Azure Speech, Google Speech, etc.)</li>
                  </ul>
                </div>
              )}
              
              <label>
                Phương thức STT
                <select
                  value={settings.provider}
                  onChange={(e) => handleProviderChange(e.target.value)}
                >
                  {providerOptions.map((option) => (
                    <option 
                      key={option.value} 
                      value={option.value}
                      disabled={option.disabled}
                    >
                      {option.label}
                    </option>
                  ))}
                </select>
              </label>
              
              {isSafari && (
                <div className="safari-hint">
                  <p>💡 <strong>Gợi ý cho Safari:</strong></p>
                  <p>Bạn có thể dùng Custom Endpoint với Azure Speech Service hoặc Google Cloud Speech. Xem hướng dẫn trong file <code>DesktopApp/ONLINE_STT_SETUP.md</code></p>
                </div>
              )}

              {/* TTS Voice Info */}
              {supportsSpeechRecognition && (
                <div className="tts-info">
                  <div className="tts-info-header">
                    <div>
                      <p><strong>🔊 Text-to-Speech:</strong></p>
                      <p className="hint">
                        Web Speech Synthesis sẽ tự động tìm giọng tiếng Việt. 
                        Nếu không có giọng tiếng Việt, sẽ dùng giọng mặc định (có thể là tiếng Anh).
                        Kiểm tra Console (F12) để xem danh sách giọng nói có sẵn.
                      </p>
                      <label className="autospeak-toggle">
                        <input
                          type="checkbox"
                          checked={settings.autoSpeakReply}
                          onChange={(e) =>
                            setSettings((prev) => ({
                              ...prev,
                              autoSpeakReply: e.target.checked,
                            }))
                          }
                        />
                        <span>Tự động đọc câu trả lời của AI</span>
                      </label>
                    </div>
                    <button className="ghost-btn" onClick={handleTestTTS} disabled={isProcessing}>
                      🔊 Test TTS
                    </button>
                  </div>
                </div>
              )}

              {settings.provider === 'custom' && (
                <div className="custom-settings">
                  <label>
                    Custom Endpoint URL
                    <input
                      type="url"
                      placeholder="https://your-server.com/api/stt"
                      value={settings.customEndpoint}
                      onChange={(e) =>
                        setSettings((prev) => ({ ...prev, customEndpoint: e.target.value }))
                      }
                    />
                  </label>
                  <label>
                    Custom API Key (tuỳ chọn)
                    <input
                      type="password"
                      value={settings.customApiKey}
                      onChange={(e) =>
                        setSettings((prev) => ({ ...prev, customApiKey: e.target.value }))
                      }
                    />
                  </label>
                  <p className="hint">
                    Endpoint cần nhận JSON {{ audio: base64, format: 'webm' }} và trả về
                    {{ text }}.
                  </p>
                </div>
              )}

              <label>
                OpenAI Model
                <select
                  value={settings.openAiModel || 'gpt-4o-mini'}
                  onChange={(e) =>
                    setSettings((prev) => ({ ...prev, openAiModel: e.target.value }))
                  }
                >
                  {openAiModelOptions.map((option) => (
                    <option key={option.value} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
              </label>

              <label>
                System Prompt (Quy tắc cho AI)
                <textarea
                  value={settings.systemPrompt || ''}
                  onChange={(e) =>
                    setSettings((prev) => ({ ...prev, systemPrompt: e.target.value }))
                  }
                  placeholder="Bạn là trợ lý AI nói tiếng Việt tự nhiên, trả lời ngắn gọn và dễ hiểu."
                  rows={4}
                  style={{ width: '100%', padding: '8px', fontSize: '14px', fontFamily: 'inherit', resize: 'vertical' }}
                />
                <p className="hint">
                  💡 System prompt này sẽ được gửi kèm mỗi lần gọi ChatGPT. Bạn có thể tùy chỉnh cách AI trả lời, phong cách, ngôn ngữ, v.v.
                </p>
              </label>

              <label>
                OpenAI API Key
                <div className="key-input-row">
                  <input
                    type="password"
                    value={settings.openAiKey}
                    onChange={(e) =>
                      setSettings((prev) => ({ ...prev, openAiKey: e.target.value }))
                    }
                    placeholder="sk-..."
                  />
                  {settings.openAiKey && settings.openAiKey.length >= 4 && (
                    <span
                      className="key-tail"
                      onMouseEnter={() => setShowOpenAiKeyTail(true)}
                      onMouseLeave={() => setShowOpenAiKeyTail(false)}
                    >
                      Hint key (hover):{' '}
                      <code>{showOpenAiKeyTail ? settings.openAiKey.slice(-4) : '••••'}</code>
                    </span>
                  )}
                </div>
              </label>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}

export default VoiceAssistant
