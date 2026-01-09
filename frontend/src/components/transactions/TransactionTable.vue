<template>
  <div class="table-wrapper">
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
          <td>{{ transaction.clientId }}</td>
          <td>{{ transaction.amount }}</td>
          <td>{{ transaction.useChip }}</td>
          <td>{{ transaction.merchant.merchantCity }}</td>
          <td>
            <button @click="$emit('view', transaction)" class="btn-small">View</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup lang="ts">
import { DateFormatter } from '../../utils/dateFormatter'
import type { Transaction } from '../../services/apiClient'

defineProps<{
  transactions: Transaction[]
  selectedCurrency: string
}>()

defineEmits<{
  view: [transaction: Transaction]
}>()

const formatDate = (dateString: string): string => {
  return DateFormatter.formatDate(dateString)
}
</script>

<style scoped>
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
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  min-width: 60px;
  transition: background-color 0.2s ease;
}

.btn-small:hover {
  background-color: #357abd;
}
</style>
