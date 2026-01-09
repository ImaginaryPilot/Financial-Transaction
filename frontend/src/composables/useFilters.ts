import { ref, computed, watch } from 'vue'

// Shape of all possible filter fields
export interface FilterOptions {
  clientId: number | null
  year: number | null
  month: number | null
  day: number | null
  cardId: number | null
  hasErrors: boolean | null
  isOnline: boolean | null
  city: string
  state: string
  amountMin: number | null
  amountMax: number | null
  transactionType: string
}

// Composable for managing filter state and logic
export function useFilters() {
  // Holds current filter values
  const filters = ref<FilterOptions>({
    clientId: null,
    year: null,
    month: null,
    day: null,
    cardId: null,
    hasErrors: null,
    isOnline: null,
    city: '',
    state: '',
    amountMin: null,
    amountMax: null,
    transactionType: '',
  })

  // Count how many filters user has set
  const activeFilterCount = computed(() => {
    const isClientIdActive = filters.value.clientId !== null && filters.value.clientId !== 0
    const isYearActive = filters.value.year !== null
    const isMonthActive = filters.value.month !== null
    const isDayActive = filters.value.day !== null
    const isCardIdActive = filters.value.cardId !== null && filters.value.cardId !== 0
    const isErrorsActive = filters.value.hasErrors !== null
    const isOnlineActive = filters.value.isOnline !== null
    const isCityActive = filters.value.city !== ''
    const isStateActive = filters.value.state !== ''
    const isAmountMinActive = filters.value.amountMin !== null && filters.value.amountMin !== 0
    const isAmountMaxActive = filters.value.amountMax !== null && filters.value.amountMax !== 0
    const isTypeActive = filters.value.transactionType !== ''

    return [
      isClientIdActive,
      isYearActive,
      isMonthActive,
      isDayActive,
      isCardIdActive,
      isErrorsActive,
      isOnlineActive,
      isCityActive,
      isStateActive,
      isAmountMinActive,
      isAmountMaxActive,
      isTypeActive,
    ].filter(Boolean).length
  })

  // Clear all filters
  const resetFilters = (): void => {
    filters.value = {
      clientId: null,
      year: null,
      month: null,
      day: null,
      city: '',
      state: '',
      amountMin: null,
      amountMax: null,
      transactionType: '',
      cardId: null,
      hasErrors: null,
      isOnline: null,
    }
  }

  // Remove a single filter
  const clearFilter = (key: keyof FilterOptions): void => {
    const stringFields: Array<keyof FilterOptions> = ['city', 'state', 'transactionType']

    if (stringFields.includes(key)) {
      filters.value[key] = '' as any
    } else {
      filters.value[key] = null as any
    }
  }

  // Clear only date filters
  const clearDate = (): void => {
    filters.value.year = null
    filters.value.month = null
    filters.value.day = null
  }

  // When Month is chosen without Year, default Year to current year.
  watch(() => filters.value.month, (newMonth) => {
    if (newMonth != null && filters.value.year == null) {
      filters.value.year = new Date().getFullYear()
    }
  })

  // When Day is chosen, ensure Month and Year are set (default to current month/year if missing)
  watch(() => filters.value.day, (newDay) => {
    if (newDay != null) {
      if (filters.value.month == null) filters.value.month = new Date().getMonth() + 1
      if (filters.value.year == null) filters.value.year = new Date().getFullYear()
    }
  })

  // Format selected date for display
  const selectedDateDisplay = computed(() => {
    const y = filters.value.year
    const m = filters.value.month
    const d = filters.value.day
    if (!y && !m && !d) return 'Any'
    const parts = [] as string[]
    if (y) parts.push(String(y))
    if (m) parts.push(String(m).padStart(2, '0'))
    if (d) parts.push(String(d).padStart(2, '0'))
    return parts.join('-')
  })

  return {
    filters,
    activeFilterCount,
    resetFilters,
    clearFilter,
    clearDate,
    selectedDateDisplay,
  }
}
