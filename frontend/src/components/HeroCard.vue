<template>
  <div
    class="group relative bg-white rounded-xl shadow-lg overflow-hidden hover:shadow-2xl transition-all duration-300 hover:-translate-y-2 border border-gray-200"
  >
    <!-- Hero Badge -->
    <div class="absolute top-4 right-4 z-10">
      <span class="px-3 py-1 text-xs font-bold rounded-full bg-hero-red text-white animate-pulse-glow"> HERÓI </span>
    </div>

    <!-- Hero Image Placeholder with gradient -->
    <div class="h-48 bg-linear-to-br from-hero-blue to-accent-purple relative overflow-hidden">
      <div class="absolute inset-0 flex items-center justify-center">
        <div class="text-white text-6xl font-comic opacity-30">
          {{ hero.heroName.charAt(0) }}
        </div>
      </div>
      <!-- Superpowers Badges -->
      <div class="absolute bottom-2 left-2 flex flex-wrap gap-1">
        <span
          v-for="power in hero.superpowers.slice(0, 3)"
          :key="power.id"
          class="px-2 py-1 text-xs font-semibold rounded-full bg-black/50 text-white backdrop-blur-sm"
        >
          {{ power.name }}
        </span>
        <span
          v-if="hero.superpowers.length > 3"
          class="px-2 py-1 text-xs font-semibold rounded-full bg-black/50 text-white backdrop-blur-sm"
        >
          +{{ hero.superpowers.length - 3 }}
        </span>
      </div>
    </div>

    <!-- Hero Info -->
    <div class="p-6">
      <div class="flex justify-between items-start mb-4">
        <div>
          <h3 class="text-xl font-bold text-gray-900 group-hover:text-hero-blue transition-colors">
            {{ hero.heroName }}
          </h3>
          <p class="text-sm text-gray-600 mt-1">
            {{ hero.name }}
          </p>
        </div>
        <div class="text-right">
          <div class="text-sm font-medium text-hero-blue">ID: #{{ hero.id }}</div>
          <div class="text-xs text-gray-500">{{ formatDate(hero.birthDate) }}</div>
        </div>
      </div>

      <!-- Stats -->
      <div class="grid grid-cols-2 gap-4 mb-6">
        <div class="text-center p-3 bg-hero-light rounded-lg">
          <div class="text-2xl font-bold text-hero-blue">{{ hero.height }}cm</div>
          <div class="text-xs text-gray-600 uppercase tracking-wide">Altura</div>
        </div>
        <div class="text-center p-3 bg-hero-light rounded-lg">
          <div class="text-2xl font-bold text-hero-blue">{{ hero.weight }}kg</div>
          <div class="text-xs text-gray-600 uppercase tracking-wide">Peso</div>
        </div>
      </div>

      <!-- Action Buttons -->
      <div class="flex space-x-3">
        <button
          @click="$emit('edit', hero)"
          class="flex-1 px-4 py-2 bg-hero-blue text-white font-semibold rounded-lg hover:bg-accent-blue transition-colors focus:outline-none focus:ring-2 focus:ring-hero-blue focus:ring-offset-2 flex items-center justify-center gap-2"
        >
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z"
            />
          </svg>
          Editar
        </button>
        <button
          @click="$emit('delete', hero)"
          class="px-4 py-2 bg-danger/10 text-danger font-semibold rounded-lg hover:bg-danger hover:text-white transition-colors focus:outline-none focus:ring-2 focus:ring-danger focus:ring-offset-2"
        >
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"
            />
          </svg>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { Hero } from '@/types'

const props = defineProps<{
  hero: Hero
}>()

const emit = defineEmits<{
  edit: [hero: Hero]
  delete: [hero: Hero]
}>()

const formatDate = (dateString: string): string => {
  const date = new Date(dateString)
  date.setDate(date.getDate() + 1)
  return date.toLocaleDateString('pt-BR', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  })
}
</script>

<style scoped>
.animate-pulse-glow {
  animation: pulse-glow 2s infinite;
}

@keyframes pulse-glow {
  0%,
  100% {
    box-shadow: 0 0 5px rgba(255, 0, 0, 0.5);
  }
  50% {
    box-shadow: 0 0 20px rgba(255, 0, 0, 0.8);
  }
}
</style>

