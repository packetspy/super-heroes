import axios from 'axios'

const baseURL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:7000'
const suffixURL = import.meta.env.VITE_SUFFIX_URL ?? 'api'

// Create axios instance with base configuration
export const apiClient = axios.create({
  baseURL: `${baseURL}/${suffixURL}`,
  headers: {
    'Content-Type': 'application/json',
  },
})

