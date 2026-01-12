<template>
  <div class="min-h-screen bg-linear-to-br from-hero-dark via-gray-900 to-hero-dark">
    <!-- Hero Section -->
    <div class="relative overflow-hidden bg-linear-to-r from-hero-blue/20 to-accent-purple/20">
      <div class="absolute inset-0 bg-grid-white/10 bg-grid-16"></div>

      <div class="relative container mx-auto px-4 py-16">
        <!-- Header -->
        <div class="flex flex-col md:flex-row justify-between items-center gap-8 mb-12">
          <div>
            <h1 class="text-4xl md:text-5xl font-bold text-white mb-4">
              <span class="text-hero-yellow">Catálogo</span>
              de Super Heróis
            </h1>
            <p class="text-gray-300 text-lg">Gerencie seus heróis favoritos e seus incríveis poderes</p>
          </div>

          <button
            @click="openCreateModal"
            class="px-8 py-4 bg-linear-to-r from-hero-blue to-accent-purple text-white font-bold rounded-2xl hover:shadow-2xl hover:scale-105 transition-all flex items-center gap-3 group"
          >
            <svg
              class="w-6 h-6 group-hover:rotate-90 transition-transform"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
            </svg>
            Adicionar Novo Herói
          </button>
        </div>

        <!-- Search Bar -->
        <div class="mb-12">
          <SearchBar v-model="searchQuery" @search="handleSearch" />
        </div>

        <!-- Stats -->
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6 mb-12">
          <div class="bg-white/10 backdrop-blur-sm rounded-2xl p-6 border border-white/20">
            <div class="text-4xl font-bold text-white mb-2">{{ totalHeroes }}</div>
            <div class="text-gray-300">Total de Heróis</div>
          </div>
          <div class="bg-white/10 backdrop-blur-sm rounded-2xl p-6 border border-white/20">
            <div class="text-4xl font-bold text-white mb-2">{{ totalSuperpowers }}</div>
            <div class="text-gray-300">Poderes Disponíveis</div>
          </div>
          <div class="bg-white/10 backdrop-blur-sm rounded-2xl p-6 border border-white/20">
            <div class="text-4xl font-bold text-white mb-2">{{ filteredHeroes.length }}</div>
            <div class="text-gray-300">Resultados da Busca</div>
          </div>
        </div>
      </div>
    </div>

    <!-- Main Content -->
    <div class="container mx-auto px-4 py-12">
      <!-- Loading State -->
      <div v-if="loading && !error" class="text-center py-12">
        <div class="inline-block animate-spin rounded-full h-16 w-16 border-b-2 border-hero-blue"></div>
        <p class="mt-4 text-white text-lg">Carregando heróis do banco de dados...</p>
      </div>

      <!-- Error State -->
      <div v-else-if="error" class="text-center py-12">
        <div class="inline-block p-4 bg-danger/20 rounded-full mb-4">
          <svg class="w-12 h-12 text-danger" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-2.5L13.732 4c-.77-.833-1.732-.833-2.464 0L4.732 16.5c-.77.833.192 2.5 1.732 2.5z"
            />
          </svg>
        </div>
        <h3 class="text-2xl font-bold text-white mb-2">Error Loading Heroes</h3>
        <p class="text-gray-300 mb-6">{{ error }}</p>
        <button
          @click="fetchHeroes"
          class="px-6 py-3 bg-hero-blue text-white rounded-xl hover:bg-accent-blue transition-colors"
        >
          Tentar Novamente
        </button>
      </div>

      <!-- Empty State -->
      <div v-else-if="!loading && filteredHeroes.length === 0" class="text-center py-12">
        <div class="inline-block p-4 bg-hero-blue/20 rounded-full mb-4">
          <svg
            xmlns="http://www.w3.org/2000/svg"
            fill="none"
            viewBox="0 0 24 24"
            stroke-width="1.5"
            stroke="currentColor"
            class="w-12 h-12 text-hero-blue"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              d="m3.75 13.5 10.5-11.25L12 10.5h8.25L9.75 21.75 12 13.5H3.75Z"
            />
          </svg>
        </div>
        <h3 class="text-2xl font-bold text-white mb-2">No Heroes Found</h3>
        <p class="text-gray-300 mb-6">
          {{ searchQuery ? 'Tente um termo de busca diferente' : 'Crie seu primeiro herói para começar!' }}
        </p>
        <button
          v-if="!searchQuery"
          @click="openCreateModal"
          class="px-6 py-3 bg-linear-to-r from-hero-blue to-accent-purple text-white rounded-xl hover:shadow-lg transition-all"
        >
          Criar Primeiro Herói
        </button>
        <button
          v-else
          @click="clearSearch"
          class="px-6 py-3 bg-gray-700 text-white rounded-xl hover:bg-gray-600 transition-colors"
        >
          Limpar Busca
        </button>
      </div>

      <!-- Heroes Grid -->
      <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-8">
        <HeroCard
          v-for="hero in filteredHeroes"
          :key="hero.id"
          :hero="hero"
          @edit="openEditModal"
          @delete="openDeleteModal"
        />
      </div>

      <!-- Load More (if pagination needed) -->
      <div v-if="filteredHeroes.length > 0" class="text-center mt-12">
        <p class="text-gray-400">Mostrando {{ filteredHeroes.length }} de {{ heroes.length }} heróis</p>
      </div>
    </div>

    <!-- Modals -->
    <HeroModal
      :is-open="isCreateModalOpen || isEditModalOpen"
      :hero="selectedHero"
      :superpowers="superpowers"
      :loading-superpowers="loadingSuperpowers"
      @close="closeModals"
      @submit="handleHeroSubmit"
    />

    <ConfirmationModal
      :is-open="isDeleteModalOpen"
      :hero="heroToDelete"
      :deleting="deleting"
      @close="closeDeleteModal"
      @confirm="confirmDelete"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useHeroes } from '@/composable/useHeroes'
import HeroCard from '@/components/HeroCard.vue'
import HeroModal from '@/components/HeroModal.vue'
import ConfirmationModal from '@/components/ConfirmationModal.vue'
import SearchBar from '@/components/SearchBar.vue'
import type { Hero, CreateHeroDto, UpdateHeroDto, ResponseError } from '@/types'

// Use heroes composable
const {
  heroes,
  superpowers,
  loading,
  loadingSuperpowers,
  error,
  searchQuery,
  filteredHeroes,
  init,
  fetchHeroes,
  createHero,
  updateHero,
  deleteHero,
  searchHeroes,
  clearSearch,
  clearSelectedHero,
  clearErrors,
} = useHeroes()

// Modal states
const isCreateModalOpen = ref(false)
const isEditModalOpen = ref(false)
const isDeleteModalOpen = ref(false)
const selectedHero = ref<Hero | null>(null)
const heroToDelete = ref<Hero | null>(null)
const deleting = ref(false)

// Computed properties
const totalHeroes = computed(() => heroes.value.length)
const totalSuperpowers = computed(() => superpowers.value.length)

// Initialize data
onMounted(async () => {
  await init()
})

// Search handlers
const handleSearch = async (query: string): Promise<void> => {
  await searchHeroes(query)
}

// Modal handlers
const openCreateModal = (): void => {
  clearErrors()
  clearSelectedHero()
  isCreateModalOpen.value = true
}

const openEditModal = (hero: Hero): void => {
  clearErrors()
  selectedHero.value = hero
  isEditModalOpen.value = true
}

const openDeleteModal = (hero: Hero): void => {
  heroToDelete.value = hero
  isDeleteModalOpen.value = true
}

const closeModals = (): void => {
  isCreateModalOpen.value = false
  isEditModalOpen.value = false
  clearSelectedHero()
  clearErrors()
}

const closeDeleteModal = (): void => {
  isDeleteModalOpen.value = false
  heroToDelete.value = null
}

// Hero CRUD operations
const handleHeroSubmit = async (heroData: CreateHeroDto, heroId?: number): Promise<void> => {
  try {
    const processedData: CreateHeroDto | UpdateHeroDto = {
      ...heroData,
      height: typeof heroData.height === 'string' ? parseFloat(heroData.height) : heroData.height,
      weight: typeof heroData.weight === 'string' ? parseFloat(heroData.weight) : heroData.weight,
      superpowerIds: heroData.superpowerIds,
    }

    if (heroId) {
      // Update existing hero
      await updateHero(heroId, processedData as UpdateHeroDto)
      // Show success message
      showToast?.(`Hero ${heroData.heroName} updated successfully!`, 'success')
    } else {
      // Create new hero
      await createHero(processedData as CreateHeroDto)
      // Show success message
      showToast?.(`Hero ${heroData.heroName} created successfully!`, 'success')
    }

    closeModals()
  } catch (error: unknown) {
    // Errors are already handled in the composable
    // Show error toast if provided by parent
    if ((error as ResponseError).response?.data?.message)
      showToast?.((error as ResponseError).response.data.message, 'error')
  }
}

const confirmDelete = async (): Promise<void> => {
  if (!heroToDelete.value) return

  deleting.value = true
  try {
    await deleteHero(heroToDelete.value.id)
    showToast?.(`Hero ${heroToDelete.value.heroName} deleted successfully!`, 'success')
    closeDeleteModal()
  } catch (err: unknown) {
    console.error('Error deleting hero:', err)
    showToast?.((err as ResponseError).response?.data?.message || 'Failed to delete hero', 'error')
  } finally {
    deleting.value = false
  }
}

// Toast functionality
import { inject } from 'vue'
import type { ToastContext } from '@/App.vue'
const toastContext = inject<ToastContext>('toast')
const showToast = toastContext?.showToast
</script>

