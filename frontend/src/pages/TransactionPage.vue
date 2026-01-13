<template>
  <div class="transaction-container">
    <div class="header-actions">
      <CurrencySelector @currency-change="onCurrencyChange" />
      <div class="action-buttons">
        <button @click="showBulkDeleteModal = true" class="btn-bulk-delete">Bulk Delete</button>
        <button @click="showCreateModal = true" class="btn-create">Create Transaction</button>
      </div>
    </div>
    
    <FilterPanel @apply="applyFilters" @reset="resetFilters" :loading="loading" />

    <PaginationControls 
      :loading="loading"
      :current-page="currentPage"
      :page-size="pageSize"
      :showLimit="true"
      :has-more="hasMore"
      @refresh="loadTransactions"
      @previous="previousPage"
      @next="nextPage"
      @limitChange="onLimitChange"
    />

    <TransactionState :error="error" :transactions="transactions">
      <TransactionTable 
        :transactions="transactions"
        :selected-currency="selectedCurrency"
        @view="viewDetails"
      />
    </TransactionState>

    <TransactionDetails 
      v-if="selectedTransaction" 
      :transaction="selectedTransaction" 
      :selected-currency="selectedCurrency" 
      @close="selectedTransaction = null"
      @deleted="handleTransactionDeleted"
      @updated="handleTransactionUpdated"
    />

    <CreateTransaction
      v-if="showCreateModal"
      @close="showCreateModal = false"
      @created="handleTransactionCreated"
    />

    <BulkDelete
      v-if="showBulkDeleteModal"
      @close="showBulkDeleteModal = false"
      @deleted="handleBulkDeleted"
    />
  </div>
</template>

<script setup lang="ts">
import { watch, ref, onMounted } from 'vue'
import { useTransactions } from '@/composables/useTransactions'
import type { Transaction } from '@/services/apiClient'
import FilterPanel from '@/components/FilterPanel.vue'
import CurrencySelector from '@/components/CurrencySelector.vue'
import TransactionDetails from '@/components/TransactionDetails.vue'
import CreateTransaction from '@/components/CreateTransaction.vue'
import BulkDelete from '@/components/BulkDelete.vue'
import PaginationControls from '@/components/transactions/PaginationControls.vue'
import TransactionTable from '@/components/transactions/TransactionTable.vue'
import TransactionState from '@/components/transactions/TransactionState.vue'
import { useRoute, useRouter} from 'vue-router'
import { TransactionQuery } from '@/types/TransactionQuery'

const route = useRoute()
const router = useRouter()
const hasMore = ref(true)

const initialQuery: Partial<TransactionQuery> = {
  clientId: route.query.clientId && !isNaN(Number(route.query.clientId)) ? Number(route.query.clientId) : undefined,
  year: route.query.year && !isNaN(Number(route.query.year)) ? Number(route.query.year) : undefined,
  previousYears: route.query.previousYears && !isNaN(Number(route.query.previousYears)) ? Number(route.query.previousYears) : undefined,
  month: route.query.month && !isNaN(Number(route.query.month)) ? Number(route.query.month) : undefined,
  day: route.query.day && !isNaN(Number(route.query.day)) ? Number(route.query.day) : undefined,
  cardId: route.query.cardId && !isNaN(Number(route.query.cardId)) ? Number(route.query.cardId) : undefined,
  merchantId: route.query.merchantId && !isNaN(Number(route.query.merchantId)) ? Number(route.query.merchantId) : undefined,
  offset: route.query.offset && !isNaN(Number(route.query.offset)) ? Number(route.query.offset) : 0,
  limit: route.query.limit && !isNaN(Number(route.query.limit)) ? Number(route.query.limit) : 20,
  city: route.query.city ? String(route.query.city) : undefined
}


// Use transactions composable
const {
  transactions,
  loading,
  error,
  transactionQuery,
  currentPage,
  pageSize,
  loadTransactions,
  previousPage,
  nextPage,
  applyFilters,
  resetFilters,
} = useTransactions(initialQuery)

// Selected transaction for modal
const selectedTransaction = ref<Transaction | null>(null)

// Create modal visibility
const showCreateModal = ref<boolean>(false)

// Bulk delete modal visibility
const showBulkDeleteModal = ref<boolean>(false)

// Selected currency
const selectedCurrency = ref<string>('USD')

// Open details modal for selected transaction
const viewDetails = (transaction: Transaction): void => {
  selectedTransaction.value = transaction
}

const loadTransactionsWithHasMore = async () => {
  await loadTransactions()
  
  hasMore.value = transactions.value.length === transactionQuery.value.limit
}


// Handle transaction deletion and refresh list
const handleTransactionDeleted = (): void => {
  loadTransactionsWithHasMore()
}

// Handle transaction update and refresh list
const handleTransactionUpdated = (): void => {
  loadTransactionsWithHasMore()
}

// Handle transaction creation and refresh list
const handleTransactionCreated = (): void => {
  loadTransactionsWithHasMore()
}

// Handle bulk deletion and refresh list
const handleBulkDeleted = (): void => {
  loadTransactionsWithHasMore()
}

// Update selected currency when user changes it
const onCurrencyChange = (currency: string): void => {
  selectedCurrency.value = currency
}

const onLimitChange = (newLimit: number) => {
  transactionQuery.value.limit = newLimit   // update the composable state
  transactionQuery.value.offset = 0        // reset offset to first page
  loadTransactionsWithHasMore()                        // reload transactions
}

// Load transactions when component mounts
onMounted(async () => {
  console.log(transactions.value)
  loadTransactionsWithHasMore()
})

// Watch for route query changes and reload transactions
watch(
  () => route.query,
  () => {
    // Update transactionQuery with new route params
    const newQuery: Partial<TransactionQuery> = {
      clientId: route.query.clientId && !isNaN(Number(route.query.clientId)) ? Number(route.query.clientId) : undefined,
      year: route.query.year && !isNaN(Number(route.query.year)) ? Number(route.query.year) : undefined,
      previousYears: route.query.previousYears && !isNaN(Number(route.query.previousYears)) ? Number(route.query.previousYears) : undefined,
      month: route.query.month && !isNaN(Number(route.query.month)) ? Number(route.query.month) : undefined,
      day: route.query.day && !isNaN(Number(route.query.day)) ? Number(route.query.day) : undefined,
      cardId: route.query.cardId && !isNaN(Number(route.query.cardId)) ? Number(route.query.cardId) : undefined,
      merchantId: route.query.merchantId && !isNaN(Number(route.query.merchantId)) ? Number(route.query.merchantId) : undefined,
      offset: route.query.offset && !isNaN(Number(route.query.offset)) ? Number(route.query.offset) : 0,
      limit: route.query.limit && !isNaN(Number(route.query.limit)) ? Number(route.query.limit) : 20,
      city: route.query.city ? String(route.query.city) : undefined
    }
    Object.assign(transactionQuery.value, newQuery)
    loadTransactions()
  }
)

watch(
  transactionQuery,
  (newQuery) => {
    const query: Record<string, string> = {}

    Object.entries(newQuery).forEach(([key, value]) => {
      if (value !== undefined && value !== null) {
        if (typeof value === 'number') {
          query[key] = String(value)
        } else if (typeof value === 'string' && value.trim() !== '') {
          query[key] = value
        }
      }
    })
    router.replace({query})
  },
  { deep: true}
)
</script>

<style scoped>
.transaction-container {
  padding: 20px 0;
}

.header-actions {
  display: flex;
  gap: 12px;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.action-buttons {
  display: flex;
  gap: 10px;
}

.btn-create {
  padding: 10px 16px;
  background-color: #27ae60;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  font-weight: 600;
  transition: background-color 0.2s ease;
}

.btn-create:hover {
  background-color: #229954;
}

.btn-create:active {
  background-color: #1e8449;
}

.btn-bulk-delete {
  padding: 10px 16px;
  background-color: #d32f2f;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  font-weight: 600;
  transition: background-color 0.2s ease;
}

.btn-bulk-delete:hover {
  background-color: #c62828;
}

.btn-bulk-delete:active {
  background-color: #b71c1c;
}
</style>
