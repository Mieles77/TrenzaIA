import { ref, watch } from 'vue'

const THEME_KEY = 'trenzaia_theme'

const currentTheme = ref(localStorage.getItem(THEME_KEY) || 'dark')

function applyTheme(theme) {
  document.documentElement.setAttribute('data-theme', theme)
  localStorage.setItem(THEME_KEY, theme)
}

// Apply on load
applyTheme(currentTheme.value)

watch(currentTheme, (newTheme) => {
  applyTheme(newTheme)
})

export function useTheme() {
  function toggleTheme() {
    currentTheme.value = currentTheme.value === 'dark' ? 'light' : 'dark'
  }

  function setTheme(theme) {
    currentTheme.value = theme
  }

  const isDark = ref(currentTheme.value === 'dark')
  watch(currentTheme, (v) => { isDark.value = v === 'dark' })

  return {
    currentTheme,
    isDark,
    toggleTheme,
    setTheme
  }
}
