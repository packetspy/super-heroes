// Hero-related types
export interface Superpower {
  id: number
  name: string
  description: string
}

export interface Hero {
  id: number
  name: string
  heroName: string
  birthDate: string
  height: number
  weight: number
  superpowers: Superpower[]
}

export interface CreateHeroDto {
  name: string
  heroName: string
  birthDate: string
  height: number | string
  weight: number | string
  superpowerIds: number[]
}

export type UpdateHeroDto = CreateHeroDto

export interface Toast {
  show: boolean
  message: string
  type: 'success' | 'error' | 'warning' | 'info'
}

// // API Response types
// export interface ApiResponse<T> {
//   data: T
//   message?: string
//   success: boolean
// }

export interface ResponseError {
  response: {
    data: {
      message: string
    }
  }
}

// Component Props types
export interface HeroCardProps {
  hero: Hero
}

export interface SearchBarProps {
  modelValue: string
}

export interface HeroModalProps {
  isOpen: boolean
  hero?: Hero | null
  superpowers: Superpower[]
  loadingSuperpowers: boolean
}

export interface ConfirmationModalProps {
  isOpen: boolean
  hero?: Hero | null
  deleting: boolean
}

