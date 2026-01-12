<template>
  <div class="w-full" ref="containerRef">
    <!-- Label -->
    <label v-if="label" class="block text-sm font-semibold text-gray-700 mb-2">
      {{ label }}
      <span v-if="required" class="text-danger">*</span>
      <span class="text-sm text-gray-500 ml-2"> ({{ selectedItems.length }} selected) </span>
    </label>

    <!-- Selected Tags Container -->
    <div
      v-if="selectedItems.length > 0"
      class="flex flex-wrap gap-2 mb-3 p-3 bg-gray-50 rounded-lg border border-gray-200 min-h-12"
    >
      <div
        v-for="item in selectedItems"
        :key="getItemValue(item)"
        class="inline-flex items-center gap-2 px-3 py-1.5 bg-hero-blue text-white text-sm font-medium rounded-full group"
      >
        <span>{{ getItemLabel(item) }}</span>
        <button type="button" @click.stop="removeItem(item)" class="text-white/80 hover:text-white transition-colors">
          <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </div>
    </div>

    <!-- Search and Dropdown -->
    <div class="relative">
      <!-- Input with search -->
      <div class="relative">
        <input
          ref="inputRef"
          v-model="searchQuery"
          type="text"
          :placeholder="placeholder"
          @focus="openDropdown"
          @keydown.escape="closeDropdown"
          @keydown.down.prevent="moveDown"
          @keydown.up.prevent="moveUp"
          @keydown.enter.prevent="selectHighlighted"
          class="w-full px-4 py-3 border-2 border-gray-300 rounded-xl focus:border-hero-blue focus:ring-2 focus:ring-hero-blue/20 outline-none transition-all pr-10"
        />
        <button
          type="button"
          @click="toggleDropdown"
          class="absolute right-3 top-1/2 transform -translate-y-1/2 text-gray-400 hover:text-gray-600"
        >
          <svg
            class="w-5 h-5 transition-transform duration-200"
            :class="{ 'rotate-180': isDropdownOpen }"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
          </svg>
        </button>
      </div>

      <!-- Dropdown -->
      <transition name="fade-slide">
        <div
          v-if="isDropdownOpen"
          ref="dropdownRef"
          class="absolute z-50 w-full mt-1 bg-white rounded-xl shadow-2xl border border-gray-200 max-h-64 overflow-y-auto"
        >
          <!-- Loading state -->
          <div v-if="loading" class="p-4 text-center">
            <div class="inline-block animate-spin rounded-full h-5 w-5 border-b-2 border-hero-blue"></div>
            <p class="mt-2 text-sm text-gray-500">Loading...</p>
          </div>

          <!-- No results -->
          <div v-else-if="filteredItems.length === 0" class="p-4 text-center text-gray-500">
            {{ searchQuery ? 'No results found' : 'No items available' }}
          </div>

          <!-- Items list -->
          <div v-else class="py-2">
            <div
              v-for="(item, index) in filteredItems"
              :key="getItemValue(item)"
              @mousedown="handleItemMouseDown(item)"
              @mouseenter="highlightedIndex = index"
              :class="[
                'px-4 py-3 cursor-pointer transition-colors flex items-center justify-between select-none',
                isSelected(item) ? 'bg-hero-blue/10 text-hero-blue' : 'hover:bg-gray-100',
                highlightedIndex === index ? 'bg-gray-100' : '',
              ]"
            >
              <div class="flex items-center gap-3">
                <div
                  :class="[
                    'w-5 h-5 rounded border flex items-center justify-center',
                    isSelected(item) ? 'bg-hero-blue border-hero-blue' : 'border-gray-300',
                  ]"
                >
                  <svg
                    v-if="isSelected(item)"
                    class="w-3.5 h-3.5 text-white"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="M5 13l4 4L19 7" />
                  </svg>
                </div>
                <div>
                  <div class="font-medium text-gray-900">{{ getItemLabel(item) }}</div>
                  <div v-if="getItemDescription(item)" class="text-sm text-gray-500 mt-0.5">
                    {{ getItemDescription(item) }}
                  </div>
                </div>
              </div>
              <span
                v-if="isSelected(item)"
                class="text-xs font-medium text-hero-blue bg-hero-blue/10 px-2 py-1 rounded-full"
              >
                Selected
              </span>
            </div>
          </div>

          <!-- Footer with select all/none -->
          <div v-if="filteredItems.length > 0 && !loading" class="border-t border-gray-200 px-4 py-2 bg-gray-50">
            <div class="flex justify-between text-sm">
              <button
                type="button"
                @mousedown.prevent="selectAll"
                class="text-hero-blue hover:text-accent-blue font-medium"
              >
                Select All
              </button>
              <button type="button" @mousedown.prevent="clearAll" class="text-gray-600 hover:text-gray-900">
                Clear All
              </button>
            </div>
          </div>
        </div>
      </transition>
    </div>

    <!-- Error message -->
    <p v-if="error" class="mt-2 text-sm text-danger">
      {{ error }}
    </p>

    <!-- Helper text -->
    <p v-if="helperText" class="mt-2 text-sm text-gray-500">
      {{ helperText }}
    </p>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onBeforeUnmount, watch, nextTick } from 'vue'

interface Props {
  modelValue: any[]
  items: any[]
  label?: string
  placeholder?: string
  loading?: boolean
  error?: string
  helperText?: string
  required?: boolean
  itemLabel?: string
  itemValue?: string
  itemDescription?: string
  maxHeight?: string
  closeOnSelect?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: () => [],
  items: () => [],
  label: '',
  placeholder: 'Search and select...',
  loading: false,
  error: '',
  helperText: '',
  required: false,
  itemLabel: 'name',
  itemValue: 'id',
  itemDescription: 'description',
  maxHeight: '16rem',
  closeOnSelect: false,
})

const emit = defineEmits<{
  'update:modelValue': [value: any[]]
  change: [value: any[]]
}>()

// Refs
const containerRef = ref<HTMLElement | null>(null)
const inputRef = ref<HTMLInputElement | null>(null)
const dropdownRef = ref<HTMLElement | null>(null)
const searchQuery = ref('')
const isDropdownOpen = ref(false)
const highlightedIndex = ref(-1)

// Computed
const selectedItems = computed(() => {
  return props.items.filter((item) => props.modelValue.includes(getItemValue(item)))
})

const filteredItems = computed(() => {
  if (!searchQuery.value.trim()) {
    return props.items
  }

  const query = searchQuery.value.toLowerCase().trim()
  return props.items.filter((item) => {
    const label = getItemLabel(item).toLowerCase()
    const description = getItemDescription(item)?.toLowerCase() || ''
    return label.includes(query) || description.includes(query)
  })
})

// Methods
const getItemLabel = (item: any): string => {
  return item[props.itemLabel] || String(item)
}

const getItemValue = (item: any): any => {
  return item[props.itemValue] || item
}

const getItemDescription = (item: any): string | undefined => {
  return item[props.itemDescription]
}

const isSelected = (item: any): boolean => {
  return props.modelValue.includes(getItemValue(item))
}

const toggleItem = (item: any): void => {
  const value = getItemValue(item)
  const newValue = [...props.modelValue]

  if (isSelected(item)) {
    const index = newValue.indexOf(value)
    if (index > -1) {
      newValue.splice(index, 1)
    }
  } else {
    newValue.push(value)
  }

  emit('update:modelValue', newValue)
  emit('change', newValue)

  // Reset highlight
  highlightedIndex.value = -1

  // Close dropdown if closeOnSelect is true
  if (props.closeOnSelect) {
    closeDropdown()
  }
}

const removeItem = (item: any): void => {
  const value = getItemValue(item)
  const newValue = props.modelValue.filter((v) => v !== value)
  emit('update:modelValue', newValue)
  emit('change', newValue)
}

const selectAll = (): void => {
  const allValues = filteredItems.value.map((item) => getItemValue(item))
  emit('update:modelValue', allValues)
  emit('change', allValues)

  if (props.closeOnSelect) {
    closeDropdown()
  }
}

const clearAll = (): void => {
  emit('update:modelValue', [])
  emit('change', [])
}

const openDropdown = (): void => {
  isDropdownOpen.value = true
  highlightedIndex.value = -1
}

const closeDropdown = (): void => {
  isDropdownOpen.value = false
  highlightedIndex.value = -1
}

const toggleDropdown = (): void => {
  if (isDropdownOpen.value) {
    closeDropdown()
  } else {
    openDropdown()
    nextTick(() => {
      inputRef.value?.focus()
    })
  }
}

const moveDown = (): void => {
  if (filteredItems.value.length === 0) return

  if (highlightedIndex.value < filteredItems.value.length - 1) {
    highlightedIndex.value++
  } else {
    highlightedIndex.value = 0
  }
}

const moveUp = (): void => {
  if (filteredItems.value.length === 0) return

  if (highlightedIndex.value > 0) {
    highlightedIndex.value--
  } else {
    highlightedIndex.value = filteredItems.value.length - 1
  }
}

const selectHighlighted = (): void => {
  if (highlightedIndex.value >= 0 && highlightedIndex.value < filteredItems.value.length) {
    const item = filteredItems.value[highlightedIndex.value]
    toggleItem(item)
  }
}

const handleItemMouseDown = (item: any): void => {
  // Use mousedown instead of click to prevent dropdown from closing prematurely
  toggleItem(item)
}

// Close dropdown when clicking outside
const handleClickOutside = (event: MouseEvent): void => {
  if (!containerRef.value) return

  const target = event.target as Node

  // Check if click is inside the component
  if (containerRef.value.contains(target)) {
    // Click is inside, don't close
    return
  }

  // Click is outside, close dropdown
  closeDropdown()
}

// Close dropdown on escape key
const handleKeydown = (event: KeyboardEvent): void => {
  if (event.key === 'Escape' && isDropdownOpen.value) {
    closeDropdown()
  }
}

// Lifecycle
onMounted(() => {
  document.addEventListener('mousedown', handleClickOutside)
  document.addEventListener('keydown', handleKeydown)
})

onBeforeUnmount(() => {
  document.removeEventListener('mousedown', handleClickOutside)
  document.removeEventListener('keydown', handleKeydown)
})

// Watch for modelValue changes to reset search
watch(
  () => props.modelValue,
  () => {
    searchQuery.value = ''
  },
)

// Watch for items changes to reset highlighted index
watch(
  () => props.items,
  () => {
    highlightedIndex.value = -1
  },
)

// Watch for dropdown open state to focus input
watch(isDropdownOpen, (isOpen) => {
  if (isOpen) {
    nextTick(() => {
      inputRef.value?.focus()
    })
  }
})
</script>

<style scoped>
.fade-slide-enter-active,
.fade-slide-leave-active {
  transition: all 0.2s ease;
}

.fade-slide-enter-from,
.fade-slide-leave-to {
  opacity: 0;
  transform: translateY(-10px);
}

/* Custom scrollbar */
::-webkit-scrollbar {
  width: 6px;
}

::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 4px;
}

::-webkit-scrollbar-thumb {
  background: #888;
  border-radius: 4px;
}

::-webkit-scrollbar-thumb:hover {
  background: #555;
}

/* Rotate animation for dropdown arrow */
.rotate-180 {
  transform: rotate(180deg);
}
</style>

