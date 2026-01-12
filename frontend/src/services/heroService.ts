import type { Hero, CreateHeroDto, UpdateHeroDto, Superpower } from '@/types'
import { apiClient } from './apiClient'

// Heroes API endpoints
export const heroService = {
  // Get all heroes
  getAll(): Promise<{ data: Hero[] }> {
    return apiClient.get('/heroes')
  },
  
  // Get hero by ID
  getById(id: number): Promise<{ data: Hero }> {
    return apiClient.get(`/heroes/${id}`)
  },
  
  // Create new hero
  create(heroData: CreateHeroDto): Promise<{ data: Hero }> {
    return apiClient.post('/heroes', heroData)
  },
  
  // Update hero
  update(id: number, heroData: UpdateHeroDto): Promise<{ data: Hero }> {
    return apiClient.put(`/heroes/${id}`, heroData)
  },
  
  // Delete hero
  delete(id: number): Promise<void> {
    return apiClient.delete(`/heroes/${id}`)
  },
  
  // Get all superpowers
  getSuperpowers(): Promise<{ data: Superpower[] }> {
    return apiClient.get('/heroes/superpowers')
  },
  
  // Search heroes by name or hero name
  search(query: string): Promise<{ data: Hero[] }> {
    return apiClient.get(`/heroes?search=${query}`)
  }
}