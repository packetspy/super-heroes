<template>
  <div class="relative w-full max-w-2xl mx-auto">
    <!-- Search Icon -->
    <div class="absolute left-4 top-1/2 transform -translate-y-1/2">
      <svg class="w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path
          stroke-linecap="round"
          stroke-linejoin="round"
          stroke-width="2"
          d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
        />
      </svg>
    </div>

    <!-- Search Input -->
    <input
      v-model="localQuery"
      @input="handleInput"
      type="search"
      placeholder="Buscar heróis por nome, nome do herói ou ID... "
      class="w-full pl-12 pr-30 py-4 bg-white/90 backdrop-blur-sm border-5 border-gray-300 rounded-2xl focus:border-hero-blue focus:ring-4 focus:ring-hero-blue/20 outline-none transition-all text-gray-900 placeholder-gray-500 shadow-lg"
    />

    <!-- Clear Button -->
    <button
      v-if="localQuery"
      @click="clearSearch"
      class="absolute right-20 top-1/2 transform -translate-y-1/2 p-1 text-gray-400 hover:text-gray-600 transition-colors"
    >
      <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
      </svg>
    </button>

    <!-- Search Button -->
    <button
      @click="handleSearch"
      class="absolute right-2 top-1/2 transform -translate-y-1/2 px-6 py-2 bg-linear-to-r from-hero-blue to-accent-purple text-white font-semibold rounded-xl hover:shadow-lg hover:scale-105 transition-all focus:outline-none focus:ring-2 focus:ring-hero-blue focus:ring-offset-2"
    >
      Buscar
    </button>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'

interface Props {
  modelValue: string
}

const props = defineProps<Props>()

const emit = defineEmits<{
  'update:modelValue': [value: string]
  search: [query: string]
}>()

const localQuery = ref(props.modelValue)

watch(
  () => props.modelValue,
  (value) => {
    localQuery.value = value
  },
)

const handleInput = (): void => {
  emit('update:modelValue', localQuery.value)
}

const handleSearch = (): void => {
  emit('search', localQuery.value)
}

const clearSearch = (): void => {
  localQuery.value = ''
  emit('update:modelValue', '')
  emit('search', '')
}
</script>

