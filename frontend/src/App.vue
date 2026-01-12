<template>
  <div id="app">
    <router-view />

    <!-- Toast Notification -->
    <div v-if="toast.show" class="fixed bottom-4 right-4 z-50">
      <div
        :class="[
          'px-6 py-4 rounded-xl shadow-2xl backdrop-blur-sm border',
          toast.type === 'success'
            ? 'bg-success/10 border-success/20 text-success'
            : 'bg-danger/10 border-danger/20 text-danger',
        ]"
      >
        <div class="flex items-center gap-3">
          <svg v-if="toast.type === 'success'" class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
          </svg>
          <svg v-else class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-2.5L13.732 4c-.77-.833-1.732-.833-2.464 0L4.732 16.5c-.77.833.192 2.5 1.732 2.5z"
            />
          </svg>
          <span>{{ toast.message }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { provide, reactive, type InjectionKey } from 'vue'
import type { Toast } from '@/types'

export interface ToastContext {
  showToast: (message: string, type?: Toast['type']) => void
}

// Create toast state
const toast = reactive<Toast>({
  show: false,
  message: '',
  type: 'success',
})

// Toast injection key
const toastKey: InjectionKey<ToastContext> = Symbol('toast')

// Show toast function
const showToast = (message: string, type: Toast['type'] = 'success'): void => {
  toast.message = message
  toast.type = type
  toast.show = true

  setTimeout(() => {
    toast.show = false
  }, 3000)
}

// Provide toast context to child components
provide(toastKey, { showToast })
</script>

<style>
/* Smooth scrolling */
html {
  scroll-behavior: smooth;
}
</style>

