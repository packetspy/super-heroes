import { ref, computed, type Ref } from 'vue'
import { heroService } from '@/services/heroService'
import type { Hero, CreateHeroDto, UpdateHeroDto, Superpower, ResponseError } from '@/types'

export function useHeroes() {
  // State with explicit types
  const heroes: Ref<Hero[]> = ref([])
  const superpowers: Ref<Superpower[]> = ref([])
  const loading: Ref<boolean> = ref(false)
  const loadingSuperpowers: Ref<boolean> = ref(false)
  const error: Ref<string | null> = ref(null)
  const errorSuperpowers: Ref<string | null> = ref(null)
  const searchQuery: Ref<string> = ref('')
  const selectedHero: Ref<Hero | null> = ref(null)

  // Computed properties
  const filteredHeroes = computed(() => {
    if (!searchQuery.value.trim()) return heroes.value

    const query = searchQuery.value.toLowerCase().trim()
    return heroes.value.filter(
      (hero) =>
        hero.name.toLowerCase().includes(query) ||
        hero.heroName.toLowerCase().includes(query) ||
        hero.id.toString().includes(query),
    )
  })

  const totalHeroes = computed(() => heroes.value.length)
  const totalSuperpowers = computed(() => superpowers.value.length)

  // Actions
  const fetchHeroes = async (): Promise<void> => {
    loading.value = true
    error.value = null
    try {
      const response = await heroService.getAll()
      heroes.value = response.data
    } catch (err: unknown) {
      error.value = (err as ResponseError).response?.data?.message || 'Failed to load heroes'
      console.error('Error fetching heroes:', err)
      throw err
    } finally {
      loading.value = false
    }
  }

  const fetchSuperpowers = async (): Promise<void> => {
    loadingSuperpowers.value = true
    errorSuperpowers.value = null
    try {
      const response = await heroService.getSuperpowers()
      superpowers.value = response.data
    } catch (err: unknown) {
      errorSuperpowers.value = (err as ResponseError).response?.data?.message || 'Failed to load superpowers'
      console.error('Error fetching superpowers:', err)
    } finally {
      loadingSuperpowers.value = false
    }
  }

  const fetchHeroById = async (id: number): Promise<Hero> => {
    loading.value = true
    try {
      const response = await heroService.getById(id)
      selectedHero.value = response.data
      return response.data
    } catch (err: unknown) {
      error.value = (err as ResponseError).response?.data?.message || `Hero with ID ${id} not found`
      console.error(`Error fetching hero ${id}:`, err)
      throw err
    } finally {
      loading.value = false
    }
  }

  const createHero = async (heroData: CreateHeroDto): Promise<Hero> => {
    loading.value = true
    try {
      const response = await heroService.create(heroData)
      const newHero = response.data
      heroes.value.push(newHero)
      return newHero
    } catch (err: unknown) {
      error.value = (err as ResponseError).response?.data?.message || 'Failed to create hero'
      console.error('Error creating hero:', err)
      throw err
    } finally {
      loading.value = false
    }
  }

  const updateHero = async (id: number, heroData: UpdateHeroDto): Promise<Hero> => {
    loading.value = true
    try {
      const response = await heroService.update(id, heroData)
      const updatedHero = response.data
      const index = heroes.value.findIndex((h) => h.id === id)
      if (index !== -1) {
        heroes.value[index] = updatedHero
      }
      return updatedHero
    } catch (err: unknown) {
      error.value = (err as ResponseError).response?.data?.message || 'Failed to update hero'
      console.error(`Error updating hero ${id}:`, err)
      throw err
    } finally {
      loading.value = false
    }
  }

  const deleteHero = async (id: number): Promise<void> => {
    loading.value = true
    try {
      await heroService.delete(id)
      heroes.value = heroes.value.filter((h) => h.id !== id)
    } catch (err: unknown) {
      error.value = (err as ResponseError).response?.data?.message || 'Failed to delete hero'
      console.error(`Error deleting hero ${id}:`, err)
      throw err
    } finally {
      loading.value = false
    }
  }

  const searchHeroes = async (query: string): Promise<void> => {
    searchQuery.value = query
    // If query is empty, refresh the full list
    if (!query.trim()) {
      await fetchHeroes()
    }
    // Otherwise, filtering is handled by the computed property
  }

  const clearSearch = (): void => {
    searchQuery.value = ''
    fetchHeroes()
  }

  const clearSelectedHero = (): void => {
    selectedHero.value = null
  }

  const clearErrors = (): void => {
    error.value = null
    errorSuperpowers.value = null
  }

  // Initialize
  const init = async (): Promise<void> => {
    try {
      await Promise.all([fetchHeroes(), fetchSuperpowers()])
    } catch (err: unknown) {
      console.error('Error initializing heroes:', err)
    }
  }

  return {
    // State
    heroes,
    superpowers,
    loading,
    loadingSuperpowers,
    error,
    errorSuperpowers,
    searchQuery,
    selectedHero,

    // Computed
    filteredHeroes,
    totalHeroes,
    totalSuperpowers,

    // Actions
    init,
    fetchHeroes,
    fetchSuperpowers,
    fetchHeroById,
    createHero,
    updateHero,
    deleteHero,
    searchHeroes,
    clearSearch,
    clearSelectedHero,
    clearErrors,
  }
}

