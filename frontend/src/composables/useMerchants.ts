import { computed, ref } from 'vue'
import apiClient, { type Merchant } from '../services/apiClient'
import type { MerchantQuery } from '@/types/MerchantQuery'

// Composable for managing merchant state and pagination
export function useMerchants(initialQuery?: Partial<MerchantQuery>) {

  const merchants = ref<Merchant[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  const merchantQuery = ref<MerchantQuery>({
    offset: 0,
    limit: 20,
    ...initialQuery
  })

  const currentPage = computed({
    get: () => Math.floor((merchantQuery.value.offset ?? 0) / (merchantQuery.value.limit ?? 20)) + 1,
    set: (page: number) => {
      merchantQuery.value.offset = ((page - 1) * (merchantQuery.value.limit ?? 20))
    }
  })
  const pageSize = computed(() => merchantQuery.value.limit ?? 20)

  // Load merchants from API with current page and filters
  const loadMerchants = async (): Promise<void> => {
    loading.value = true
    error.value = null
    
    try {
      const filters: Record<string, any> = {}
      
      if (merchantQuery.value.id !== undefined && merchantQuery.value.id !== null) filters.Id = merchantQuery.value.id
      if (merchantQuery.value.rawId !== undefined && merchantQuery.value.rawId !== null) filters.RawId = merchantQuery.value.rawId
      if (merchantQuery.value.city !== undefined && merchantQuery.value.city !== null) filters.City = merchantQuery.value.city
      if (merchantQuery.value.state !== undefined && merchantQuery.value.state !== null) filters.State = merchantQuery.value.state
      if (merchantQuery.value.zip !== undefined && merchantQuery.value.zip !== null) filters.Zip = merchantQuery.value.zip
      if (merchantQuery.value.mcc !== undefined && merchantQuery.value.mcc !== null) filters.Mcc = merchantQuery.value.mcc

      const response = await apiClient.listMerchants(
        merchantQuery.value.offset ?? 0,
        merchantQuery.value.limit ?? 20,
        filters
      )
      merchants.value = Array.isArray(response) ? response : []
    } catch (err: any) {
      if (err.response?.data?.errors) {
        const firstError = Object.values(err.response.data.errors)[0] as string
        error.value = firstError || 'Failed to load merchants. Please try again.'
      } else {
        error.value = 'Failed to load merchants. Please try again.'
      }
    } finally {
      loading.value = false
    }
  }

  // Navigate to previous page
  const previousPage = (): void => {
    if (currentPage.value > 1) {
      currentPage.value--
      loadMerchants()
    }
  }

  // Navigate to next page
  const nextPage = (): void => {
    currentPage.value++
    loadMerchants()
  }

  // Apply filters and reload merchants
  const applyFilters = (filters: Partial<MerchantQuery>) => {
    // Reset pagination to first page
    merchantQuery.value.offset = 0
    
    // Clear all filter fields first
    merchantQuery.value.id = undefined
    merchantQuery.value.rawId = undefined
    merchantQuery.value.city = undefined
    merchantQuery.value.state = undefined
    merchantQuery.value.zip = undefined
    merchantQuery.value.mcc = undefined
    
    // Apply new filters
    Object.assign(merchantQuery.value, filters)
    
    loadMerchants()
  }

  // Clear filters and reload merchants
  const resetFilters = (): void => {
    merchantQuery.value.offset = 0
    merchantQuery.value.limit = 20
    merchantQuery.value.id = undefined
    merchantQuery.value.rawId = undefined
    merchantQuery.value.city = undefined
    merchantQuery.value.state = undefined
    merchantQuery.value.zip = undefined
    merchantQuery.value.mcc = undefined
    loadMerchants()
  }

  return {
    merchants,
    loading,
    error,
    merchantQuery,
    currentPage,
    pageSize,
    loadMerchants,
    previousPage,
    nextPage,
    applyFilters,
    resetFilters,
  }
}
