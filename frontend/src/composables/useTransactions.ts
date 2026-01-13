import { computed, ref } from 'vue'
import apiClient, { type Transaction } from '../services/apiClient'
import type { FilterOptions } from './useFilters'
import { TransactionQuery } from '@/types/TransactionQuery'

// Composable for managing transaction state and pagination
export function useTransactions(initialQuery?: Partial<TransactionQuery>) {

  const transactions = ref<Transaction[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  const transactionQuery = ref<TransactionQuery>({
    offset: 0,
    limit: 20,
    orderBy: 'Date',
    orderDir: 'Asc',
    ...initialQuery
  })

  const currentPage = computed({
    get: () => Math.floor((transactionQuery.value.offset ?? 0) / (transactionQuery.value.limit ?? 20)) + 1,
    set: (page: number) => {
      transactionQuery.value.offset = ((page - 1) * (transactionQuery.value.limit ?? 20))
      // loadTransactions()
    }
  })
  const pageSize = computed(() => transactionQuery.value.limit ?? 20)
  const activeFilters = ref<FilterOptions | null>(null)

  // Load transactions from API with current page and filters
  const loadTransactions = async (): Promise<void> => {
    loading.value = true
    error.value = null
    
    try {
      const response = await apiClient.listTransactions(transactionQuery.value)
      transactions.value = Array.isArray(response) ? response : (response.data || [])

      // transactionQuery.value.limit = response.pageSize
      // transactionQuery.value.offset = ((response.page || 1) - 1) * (response.pageSize || 20)
    } catch (err: any) {
    if (err.response?.data?.errors) {
      const firstError = Object.values(err.response.data.errors)[0] as string
      error.value = firstError || 'Failed to load transactions. Please try again.'
    } else {
      error.value = 'Failed to load transactions. Please try again.'
    }
    } finally {
      loading.value = false
    }
  }

  // Navigate to previous page
  const previousPage = (): void => {
    if (currentPage.value > 1) {
      currentPage.value--
      loadTransactions()
    }
  }

  // Navigate to next page
  const nextPage = (): void => {
    currentPage.value++
    loadTransactions()
  }

  // Apply filters and reload transactions
  const applyFilters = (filters: FilterOptions) => {
    // Reset pagination to first page
    transactionQuery.value.offset = 0
    
    // Clear all filter fields first
    transactionQuery.value.clientId = undefined
    transactionQuery.value.year = undefined
    transactionQuery.value.previousYears = undefined
    transactionQuery.value.month = undefined
    transactionQuery.value.day = undefined
    transactionQuery.value.cardId = undefined
    transactionQuery.value.merchantId = undefined
    transactionQuery.value.city = undefined
    
    // Apply new filters
    Object.assign(transactionQuery.value, filters)
    
    loadTransactions()
  }

  // Clear filters and reload transactions
  const resetFilters = (): void => {
    transactionQuery.value.offset = 0
    transactionQuery.value.limit = 20
    transactionQuery.value.clientId = undefined
    transactionQuery.value.year = undefined
    transactionQuery.value.previousYears = undefined
    transactionQuery.value.month = undefined
    transactionQuery.value.day = undefined
    transactionQuery.value.cardId = undefined
    transactionQuery.value.merchantId = undefined
    transactionQuery.value.city = undefined
    transactionQuery.value.orderBy = 'Date'
    transactionQuery.value.orderDir = 'Asc'
    loadTransactions()
  }

  return {
    transactions,
    loading,
    error,
    transactionQuery,
    currentPage,
    pageSize,
    activeFilters,
    loadTransactions,
    previousPage,
    nextPage,
    applyFilters,
    resetFilters,
  }
}
