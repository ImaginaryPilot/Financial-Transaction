import { ref, computed } from 'vue'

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
  orderBy: string | null
  orderDir: string | null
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
    orderBy: 'Date',
    orderDir: 'Asc',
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
    // Only count ordering as active if it's different from the defaults (Date/Asc)
    const isOrderByActive = filters.value.orderBy !== null && filters.value.orderBy !== 'Date'
    const isOrderDirActive = filters.value.orderDir !== null && filters.value.orderDir !== 'Asc'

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
      isOrderByActive,
      isOrderDirActive,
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
      orderBy: 'Date',
      orderDir: 'Asc',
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

  // Clear ordering filters
  const clearOrdering = (): void => {
    filters.value.orderBy = null
    filters.value.orderDir = null
  }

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
    clearOrdering,
    selectedDateDisplay,
  }
}
