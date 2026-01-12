<template>
  <!-- Modal Backdrop -->
  <transition name="fade">
    <div
      v-if="isOpen"
      @click="close"
      class="fixed inset-0 bg-black/70 backdrop-blur-sm z-50 flex items-center justify-center p-4"
    >
      <!-- Modal Content -->
      <transition name="slide-up">
        <div
          v-if="isOpen"
          @click.stop
          class="bg-white rounded-2xl shadow-2xl w-full max-w-2xl max-h-[90vh] overflow-y-auto"
        >
          <!-- Modal Header -->
          <div class="sticky top-0 bg-linear-to-r from-hero-blue to-accent-purple p-6 rounded-t-2xl">
            <div class="flex items-center justify-between">
              <h2 class="text-2xl font-bold text-white">
                {{ isEdit ? 'Editar Herói' : 'Criar Novo Herói' }}
              </h2>
              <button @click="close" class="text-white/80 hover:text-white transition-colors">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
                </svg>
              </button>
            </div>
          </div>

          <!-- Modal Body -->
          <div class="p-6">
            <form @submit.prevent="handleSubmit">
              <div class="space-y-6">
                <!-- Hero Info Section -->
                <div class="grid md:grid-cols-2 gap-6">
                  <!-- Real Name -->
                  <div>
                    <label class="block text-sm font-semibold text-gray-700 mb-2"> Nome Real * </label>
                    <input
                      v-model="form.name"
                      type="text"
                      required
                      class="w-full px-4 py-3 border-2 border-gray-300 rounded-xl focus:border-hero-blue focus:ring-2 focus:ring-hero-blue/20 outline-none transition-all"
                      placeholder="Enter real name"
                    />
                  </div>

                  <!-- Hero Name -->
                  <div>
                    <label class="block text-sm font-semibold text-gray-700 mb-2"> Nome do Herói * </label>
                    <input
                      v-model="form.heroName"
                      type="text"
                      required
                      class="w-full px-4 py-3 border-2 border-gray-300 rounded-xl focus:border-hero-blue focus:ring-2 focus:ring-hero-blue/20 outline-none transition-all"
                      placeholder="Enter hero name"
                    />
                    <p v-if="errors.heroName" class="mt-2 text-sm text-danger">
                      {{ errors.heroName }}
                    </p>
                  </div>

                  <!-- Birth Date -->
                  <div>
                    <label class="block text-sm font-semibold text-gray-700 mb-2"> Data de Nascimento * </label>
                    <input
                      v-model="form.birthDate"
                      type="date"
                      required
                      class="w-full px-4 py-3 border-2 border-gray-300 rounded-xl focus:border-hero-blue focus:ring-2 focus:ring-hero-blue/20 outline-none transition-all"
                    />
                  </div>

                  <!-- Height -->
                  <div>
                    <label class="block text-sm font-semibold text-gray-700 mb-2"> Altura (cm) * </label>
                    <input
                      v-model="form.height"
                      type="number"
                      step="0.1"
                      min="0"
                      required
                      class="w-full px-4 py-3 border-2 border-gray-300 rounded-xl focus:border-hero-blue focus:ring-2 focus:ring-hero-blue/20 outline-none transition-all"
                      placeholder="e.g., 185.5"
                    />
                  </div>

                  <!-- Weight -->
                  <div>
                    <label class="block text-sm font-semibold text-gray-700 mb-2"> Peso (kg) * </label>
                    <input
                      v-model="form.weight"
                      type="number"
                      step="0.1"
                      min="0"
                      required
                      class="w-full px-4 py-3 border-2 border-gray-300 rounded-xl focus:border-hero-blue focus:ring-2 focus:ring-hero-blue/20 outline-none transition-all"
                      placeholder="e.g., 85.2"
                    />
                  </div>
                </div>

                <!-- Superpowers Section with MultiSelectTags -->
                <div>
                  <MultiSelectTags
                    v-model="form.superpowerIds"
                    :items="superpowers"
                    :loading="loadingSuperpowers"
                    :error="errors.superpowers"
                    label="Superpoderes"
                    required
                    placeholder="Buscar superpoderes por nome ou descrição..."
                    helper-text="Selecione um ou mais superpoderes para este herói"
                    item-label="name"
                    item-value="id"
                    item-description="description"
                    @change="handleSuperpowersChange"
                  />
                </div>

                <!-- Action Buttons -->
                <div class="flex gap-4 pt-6 border-t border-gray-200">
                  <button
                    type="button"
                    @click="close"
                    class="flex-1 px-6 py-3 border-2 border-gray-300 text-gray-700 font-semibold rounded-xl hover:bg-gray-50 transition-colors"
                  >
                    Cancel
                  </button>
                  <button
                    type="submit"
                    :disabled="submitting"
                    :class="[
                      'flex-1 px-6 py-3 bg-linear-to-r from-hero-blue to-accent-purple text-white font-semibold rounded-xl transition-all',
                      submitting ? 'opacity-70 cursor-not-allowed' : 'hover:shadow-lg hover:scale-105',
                    ]"
                  >
                    <span v-if="submitting" class="flex items-center justify-center gap-2">
                      <div class="animate-spin rounded-full h-4 w-4 border-b-2 border-white"></div>
                      Processing...
                    </span>
                    <span v-else>
                      {{ isEdit ? 'Atualizar Herói' : 'Criar Herói' }}
                    </span>
                  </button>
                </div>
              </div>
            </form>
          </div>
        </div>
      </transition>
    </div>
  </transition>
</template>

<script setup lang="ts">
import { ref, watch, computed } from 'vue'
import MultiSelectTags from './MultiSelectTags.vue'
import type { Hero, Superpower, CreateHeroDto, UpdateHeroDto, ResponseError } from '@/types'

interface Props {
  isOpen: boolean
  hero?: Hero | null
  superpowers: Superpower[]
  loadingSuperpowers: boolean
}

const props = defineProps<Props>()

const emit = defineEmits<{
  close: []
  submit: [heroData: CreateHeroDto | UpdateHeroDto, heroId?: number]
}>()

// Import MultiSelectTags component
// Already imported at top
const form = ref<CreateHeroDto | UpdateHeroDto>({
  name: '',
  heroName: '',
  birthDate: '',
  height: '',
  weight: '',
  superpowerIds: [],
})

const errors = ref<Record<string, string>>({})
const submitting = ref(false)
const isEdit = computed(() => !!props.hero?.id)

// Initialize form when modal opens or hero changes
watch(
  () => props.isOpen,
  (isOpen) => {
    if (isOpen) resetForm()
    if (props.hero) loadHeroData()
  },
)

watch(
  () => props.hero,
  (hero) => {
    if (hero) loadHeroData()
  },
)

const loadHeroData = (): void => {
  if (!props.hero) return

  form.value = {
    name: props.hero.name,
    heroName: props.hero.heroName,
    birthDate: props.hero.birthDate.split('T')[0] || '',
    height: props.hero.height.toString(),
    weight: props.hero.weight.toString(),
    superpowerIds: props.hero.superpowers?.map((p) => p.id) || [],
  }
}

const resetForm = (): void => {
  form.value = {
    name: '',
    heroName: '',
    birthDate: '',
    height: '',
    weight: '',
    superpowerIds: [],
  }
  errors.value = {}
}

const validateForm = (): boolean => {
  errors.value = {}
  if (form.value.superpowerIds.length === 0) errors.value.superpowers = 'Please select at least one superpower'
  return Object.keys(errors.value).length === 0
}

const handleSuperpowersChange = (selectedIds: number[]): void => {
  // Clear error when user selects something
  if (selectedIds.length > 0 && errors.value.superpowers) delete errors.value.superpowers
}

const handleSubmit = async (): Promise<void> => {
  if (!validateForm()) return

  submitting.value = true

  const heroData: CreateHeroDto | UpdateHeroDto = {
    ...form.value,
    birthDate: new Date(form.value.birthDate).toISOString(),
    height: parseFloat(form.value.height.toLocaleString()),
    weight: parseFloat(form.value.weight.toLocaleString()),
  }

  try {
    await emit('submit', heroData, props.hero?.id)
    close()
  } catch (error: unknown) {
    if ((error as ResponseError).response?.data?.message)
      if ((error as ResponseError).response.data.message.includes('already exists'))
        errors.value.heroName = (error as ResponseError).response.data.message
      else errors.value.general = (error as ResponseError).response.data.message
  } finally {
    submitting.value = false
  }
}

const close = (): void => {
  emit('close')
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

.slide-up-enter-active,
.slide-up-leave-active {
  transition: all 0.3s ease;
}

.slide-up-enter-from,
.slide-up-leave-to {
  opacity: 0;
  transform: translateY(20px);
}
</style>

