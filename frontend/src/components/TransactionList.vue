<template>
  <div class="transaction-container">
    <div class="header-actions">
      <CurrencySelector @currency-change="onCurrencyChange" />
      <button @click="showCreateModal = true" class="btn-create"> Create Transaction</button>
    </div>
    
    <FilterPanel @apply="applyFilters" @reset="resetFilters" :loading="loading" />

    <PaginationControls 
      :loading="loading"
      :current-page="currentPage"
      :page-size="pageSize"
      @refresh="loadTransactions"
      @previous="previousPage"
      @next="nextPage"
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

    <CreateTransactionModal
      v-if="showCreateModal"
      @close="showCreateModal = false"
      @created="handleTransactionCreated"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useTransactions } from '../composables/useTransactions'
import type { Transaction } from '../services/apiClient'
import FilterPanel from './FilterPanel.vue'
import CurrencySelector from './CurrencySelector.vue'
import TransactionDetails from './TransactionDetails.vue'
import CreateTransactionModal from './CreateTransaction.vue'
import PaginationControls from './transactions/PaginationControls.vue'
import TransactionTable from './transactions/TransactionTable.vue'
import TransactionState from './transactions/TransactionState.vue'

// Use transactions composable
const {
  transactions,
  loading,
  error,
  currentPage,
  pageSize,
  loadTransactions,
  previousPage,
  nextPage,
  applyFilters,
  resetFilters,
} = useTransactions()

// Selected transaction for modal
const selectedTransaction = ref<Transaction | null>(null)

// Create modal visibility
const showCreateModal = ref<boolean>(false)

// Selected currency
const selectedCurrency = ref<string>('USD')

// Open details modal for selected transaction
const viewDetails = (transaction: Transaction): void => {
  selectedTransaction.value = transaction
}

// Handle transaction deletion and refresh list
const handleTransactionDeleted = (): void => {
  loadTransactions()
}

// Handle transaction update and refresh list
const handleTransactionUpdated = (): void => {
  loadTransactions()
}

// Handle transaction creation and refresh list
const handleTransactionCreated = (): void => {
  loadTransactions()
}

// Update selected currency when user changes it
const onCurrencyChange = (currency: string): void => {
  selectedCurrency.value = currency
}

// Load transactions when component mounts
onMounted(() => {
  loadTransactions()
})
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
</style>
