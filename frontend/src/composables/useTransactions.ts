import { ref } from 'vue'
import apiClient, { type Transaction } from '../services/apiClient'
import type { FilterOptions } from './useFilters'

// Composable for managing transaction state and pagination
export function useTransactions() {

  const transactions = ref<Transaction[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)
  const currentPage = ref(1)
  const pageSize = ref(20)
  const activeFilters = ref<FilterOptions | null>(null)

  // Load transactions from API with current page and filters
  const loadTransactions = async (): Promise<void> => {
    loading.value = true
    error.value = null
    
    try {
      const response = await apiClient.listTransactions(
        currentPage.value, 
        pageSize.value, 
        activeFilters.value || undefined
      )
      transactions.value = Array.isArray(response) ? response : (response.data || [])
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'Failed to load transactions'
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
  const applyFilters = (filters: FilterOptions): void => {
    activeFilters.value = filters
    currentPage.value = 1
    loadTransactions()
  }

  // Clear filters and reload transactions
  const resetFilters = (): void => {
    activeFilters.value = null
    currentPage.value = 1
    loadTransactions()
  }

  return {
    transactions,
    loading,
    error,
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
