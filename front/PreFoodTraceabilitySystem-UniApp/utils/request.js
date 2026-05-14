import config from './config'

function extractDateFormatMessage(error) {
  if (!error || !error.errors || typeof error.errors !== 'object') {
    return ''
  }

  const keys = Object.keys(error.errors)
  const hasHarvestDateError = keys.some((key) => /harvestdate/i.test(key))
  const hasInboundDateError = keys.some((key) => /inbounddate/i.test(key))

  if (hasHarvestDateError && hasInboundDateError) {
    return '采收日期和入库日期格式错误，请使用 yyyy-MM-dd 格式'
  }

  if (hasHarvestDateError) {
    return '采收日期格式错误，请使用 yyyy-MM-dd 格式'
  }

  if (hasInboundDateError) {
    return '入库日期格式错误，请使用 yyyy-MM-dd 格式'
  }

  return ''
}

function normalizeError(error) {
  if (!error) {
    return { message: '请求失败' }
  }

  if (typeof error === 'string') {
    return { message: error }
  }

  if (typeof error === 'object') {
    const dateFormatMessage = extractDateFormatMessage(error)
    if (dateFormatMessage) {
      return { ...error, message: dateFormatMessage }
    }

    if (typeof error.message === 'string') {
      return error
    }

    if (error.errors && typeof error.errors === 'object') {
      const messages = Object.values(error.errors)
        .flat()
        .filter((item) => typeof item === 'string')

      if (messages.length > 0) {
        return { ...error, message: messages[0] }
      }
    }

    if (typeof error.title === 'string') {
      return { ...error, message: error.title }
    }
  }

  return { message: '请求失败', raw: error }
}

export function request({ url, method = 'GET', data, header = {} }) {
  const token = uni.getStorageSync('token')

  return new Promise((resolve, reject) => {
    uni.request({
      url: `${config.API_BASE_URL}${url}`,
      method,
      data,
      header: {
        'Content-Type': 'application/json',
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
        ...header
      },
      success: (res) => {
        if (res.statusCode >= 200 && res.statusCode < 300) {
          resolve(res.data)
          return
        }

        reject(normalizeError(res.data))
      },
      fail: (error) => reject(normalizeError(error))
    })
  })
}
