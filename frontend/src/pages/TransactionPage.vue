<template>
  <div class="transaction-container">
    <CurrencySelector @currency-change="onCurrencyChange" />
    
    <FilterPanel @apply="applyFilters" @reset="resetFilters" :loading="loading" />

    <PaginationControls 
      :loading="loading"
      :current-page="currentPage"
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
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useTransactions } from '../composables/useTransactions'
import type { Transaction } from '../services/apiClient'
import FilterPanel from '../components/FilterPanel.vue'
import CurrencySelector from '../components/CurrencySelector.vue'
import TransactionDetails from '../components/TransactionDetails.vue'
import PaginationControls from '../components/transactions/PaginationControls.vue'
import TransactionTable from '../components/transactions/TransactionTable.vue'
import TransactionState from '../components/transactions/TransactionState.vue'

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
</style>
