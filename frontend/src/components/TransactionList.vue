<template>
  <div class="transaction-container">
    <CurrencySelector @currency-change="onCurrencyChange" />
    
    <FilterPanel @apply="applyFilters" @reset="resetFilters" :loading="loading" />

    <div class="controls">
      <button @click="loadTransactions" :disabled="loading" class="btn-refresh">
        {{ loading ? 'Loading...' : 'Refresh' }}
      </button>
      <div class="pagination">
        <button @click="previousPage" :disabled="currentPage === 1" class="btn-nav">Previous</button>
        <span class="page-info">Page {{ currentPage }}</span>
        <button @click="nextPage" class="btn-nav">Next</button>
      </div>
    </div>

    <div v-if="error" class="error-message">
      <strong>Error:</strong> {{ error }}
    </div>

    <div v-if="transactions.length > 0" class="table-wrapper">
      <table class="transactions-table">
        <thead>
          <tr>
            <th>ID</th>
            <th>Date</th>
            <th>Client ID</th>
            <th>Amount ({{ selectedCurrency }})</th>
            <th>Type</th>
            <th>Merchant City</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="transaction in transactions" :key="transaction.id" class="transaction-row">
            <td>{{ transaction.id }}</td>
            <td>{{ formatDate(transaction.date) }}</td>
            <td>{{ transaction.client_id }}</td>
            <td>{{ formatTransactionAmount(transaction.amount) }}</td>
            <td>{{ transaction.use_chip }}</td>
            <td>{{ transaction.merchant.merchant_city }}</td>
            <td>
              <button @click="viewDetails(transaction)" class="btn-small">View</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div v-else class="no-data-message">
      No transactions found. Try changing your filter settings.
    </div>

    <TransactionDetails 
      v-if="selectedTransaction" 
      :transaction="selectedTransaction" 
      :selected-currency="selectedCurrency" 
      @close="selectedTransaction = null" 
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import apiClient, { type Transaction } from '../services/apiClient'
import currencyConverter from '../services/currencyConverter'
import FilterPanel, { type FilterOptions } from './FilterPanel.vue'
import CurrencySelector from './CurrencySelector.vue'
import TransactionDetails from './TransactionDetails.vue'

// List of transactions
const transactions = ref<Transaction[]>([])

// Loading indicator
const loading = ref(false)

// Error message if any
const error = ref<string | null>(null)

// Current page for pagination
const currentPage = ref(1)

// Number of items per page
const pageSize = ref(20)

// Selected transaction for modal
const selectedTransaction = ref<Transaction | null>(null)

// Active filters from FilterPanel
const activeFilters = ref<FilterOptions | null>(null)

// SSelected currency
const selectedCurrency = ref<string>('USD')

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
    transactions.value = Array.isArray(response) ? response : response.data || []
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

// Update selected currency when user changes it
const onCurrencyChange = (currency: string): void => {
  selectedCurrency.value = currency
}

// Convert amount to selected currency and format
const formatTransactionAmount = async (amount: number): Promise<string> => {
  const convertedAmount = await currencyConverter.convert(amount, 'USD', selectedCurrency.value)
  return currencyConverter.formatCurrency(convertedAmount, selectedCurrency.value)
}

// Open details modal for selected transaction
const viewDetails = (transaction: Transaction): void => {
  selectedTransaction.value = transaction
}

// Format date to readable format
const formatDate = (dateString: string): string => {
  return new Date(dateString).toLocaleDateString()
}

// Load transactions when component mounts
onMounted(() => {
  loadTransactions()
})
</script>

<style scoped>
/* Main container for transaction section */
.transaction-container {
  padding: 20px 0;
}

.controls {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  gap: 20px;
  margin-top: 20px;
}

button {
  padding: 8px 16px;
  background-color: #4a90e2;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
}

button:hover:not(:disabled) {
  background-color: #357abd;
}

button:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}

.pagination {
  display: flex;
  align-items: center;
  gap: 10px;
}

.page-info {
  font-weight: 600;
  min-width: 70px;
  text-align: center;
}

.error-message {
  padding: 12px;
  background-color: #ffe6e6;
  color: #cc0000;
  border-radius: 4px;
  margin-bottom: 20px;
  border-left: 4px solid #cc0000;
}

.table-wrapper {
  overflow-x: auto;
}

.transactions-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

.transactions-table th {
  background-color: #f5f5f5;
  padding: 12px;
  text-align: left;
  font-weight: 600;
  border-bottom: 2px solid #ddd;
}

.transactions-table td {
  padding: 12px;
  border-bottom: 1px solid #eee;
}

.transaction-row:hover {
  background-color: #f9f9f9;
}

.btn-small {
  padding: 4px 12px;
  font-size: 12px;
  background-color: #4a90e2;
  min-width: 60px;
}

.no-data-message {
  text-align: center;
  padding: 40px 20px;
  color: #999;
  font-size: 16px;
}
</style>
