<template>
  <!-- Modal Backdrop -->
  <transition name="fade">
    <div v-if="isOpen" class="fixed inset-0 bg-black/60 backdrop-blur-sm z-50 flex items-center justify-center p-4">
      <!-- Modal Content -->
      <transition name="pop">
        <div v-if="isOpen" class="bg-white rounded-2xl shadow-2xl w-full max-w-md overflow-hidden">
          <!-- Warning Icon -->
          <div class="p-8 text-center">
            <div class="mx-auto w-20 h-20 bg-danger/10 rounded-full flex items-center justify-center mb-6">
              <svg class="w-10 h-10 text-danger" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path
                  stroke-linecap="round"
                  stroke-linejoin="round"
                  stroke-width="2"
                  d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-2.5L13.732 4c-.77-.833-1.732-.833-2.464 0L4.732 16.5c-.77.833.192 2.5 1.732 2.5z"
                />
              </svg>
            </div>

            <h3 class="text-2xl font-bold text-gray-900 mb-2">Deletar Herói</h3>

            <p class="text-gray-600 mb-8">
              Tem certeza de que deseja deletar
              <span class="font-semibold text-hero-blue">{{ hero?.heroName }}</span
              >? Esta ação não pode ser desfeita.
            </p>

            <div class="flex gap-4">
              <button
                @click="close"
                class="flex-1 px-6 py-3 border-2 border-gray-300 text-gray-700 font-semibold rounded-xl hover:bg-gray-50 transition-colors"
              >
                Cancel
              </button>
              <button
                @click="confirmDelete"
                :disabled="deleting"
                :class="[
                  'flex-1 px-6 py-3 bg-danger text-white font-semibold rounded-xl transition-all',
                  deleting ? 'opacity-70 cursor-not-allowed' : 'hover:bg-red-700',
                ]"
              >
                <span v-if="deleting" class="flex items-center justify-center gap-2">
                  <div class="animate-spin rounded-full h-4 w-4 border-b-2 border-white"></div>
                  Deletando...
                </span>
                <span v-else> Deletar Para Sempre </span>
              </button>
            </div>
          </div>
        </div>
      </transition>
    </div>
  </transition>
</template>

<script setup lang="ts">
import type { Hero } from '@/types'

defineProps<{
  isOpen: boolean
  hero: Hero | null
  deleting: boolean
}>()

const emit = defineEmits(['close', 'confirm'])

const close = () => {
  emit('close')
}

const confirmDelete = () => {
  emit('confirm')
}
</script>

<style scoped>
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.3s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}

.pop-enter-active,
.pop-leave-active {
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
}

.pop-enter-from,
.pop-leave-to {
  opacity: 0;
  transform: scale(0.9);
}
</style>

