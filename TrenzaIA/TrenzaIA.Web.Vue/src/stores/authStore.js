import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useAuthStore = defineStore('auth', () => {
  const TOKEN_KEY = 'trenza_token'
  const USER_KEY = 'trenza_user'

  const token = ref(localStorage.getItem(TOKEN_KEY) || null)
  const user = ref(JSON.parse(localStorage.getItem(USER_KEY) || 'null'))

  const isAuthenticated = computed(() => !!token.value)
  const userName = computed(() => user.value?.nombre || user.value?.email || 'Estudiante')
  const userInitials = computed(() => {
    const name = userName.value
    const parts = name.split(' ')
    return parts.length >= 2
      ? (parts[0][0] + parts[1][0]).toUpperCase()
      : name.substring(0, 2).toUpperCase()
  })

  function setAuth(tokenValue, userData = null) {
    token.value = tokenValue
    localStorage.setItem(TOKEN_KEY, tokenValue)

    let decodedId = null
    try {
      const payloadBase64 = tokenValue.split('.')[1]
      const payloadDecoded = JSON.parse(atob(payloadBase64))
      decodedId = payloadDecoded.sub || payloadDecoded.nameid || null
    } catch (e) {
      console.warn("No se pudo decodificar el JWT")
    }

    if (userData) {
      if (decodedId) userData.id = parseInt(decodedId, 10)
      user.value = userData
      localStorage.setItem(USER_KEY, JSON.stringify(userData))
    } else if (user.value && decodedId) {
      user.value.id = parseInt(decodedId, 10)
      localStorage.setItem(USER_KEY, JSON.stringify(user.value))
    }
  }

  function logout() {
    token.value = null
    user.value = null
    localStorage.removeItem(TOKEN_KEY)
    localStorage.removeItem(USER_KEY)
  }

  return {
    token,
    user,
    isAuthenticated,
    userName,
    userInitials,
    setAuth,
    logout
  }
})
