<template>
  <div class="table-wrapper">
    <table class="merchants-table">
      <thead>
        <tr>
          <th>ID</th>
          <th>Raw Merchant ID</th>
          <th>City</th>
          <th>State</th>
          <th>Zip Code</th>
          <th>MCC</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="merchant in merchants" :key="merchant.id" class="merchant-row">
          <td>{{ merchant.id }}</td>
          <td>{{ merchant.rawMerchantId }}</td>
          <td>{{ merchant.merchantCity }}</td>
          <td>{{ merchant.merchantState || '-' }}</td>
          <td>{{ merchant.zip || '-' }}</td>
          <td>{{ merchant.mcc }}</td>
          <td>
            <button @click="$emit('viewTransactions', merchant)" class="btn-transactions">View Transactions</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup lang="ts">
import type { Merchant } from '../../services/apiClient'

defineProps<{
  merchants: Merchant[]
}>()

defineEmits<{
  viewTransactions: [merchant: Merchant]
}>()
</script>

<style scoped>
.table-wrapper {
  overflow-x: auto;
}

.merchants-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

.merchants-table th {
  background-color: #f5f5f5;
  padding: 12px;
  text-align: left;
  font-weight: 600;
  border-bottom: 2px solid #ddd;
  color: #333;
}

.merchants-table td {
  padding: 12px;
  border-bottom: 1px solid #eee;
  color: #555;
}

.merchant-row:hover {
  background-color: #f9f9f9;
}

.merchants-table tr:last-child td {
  border-bottom: 2px solid #ddd;
}

.btn-transactions {
  padding: 6px 12px;
  background-color: #2196f3;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 12px;
  font-weight: 600;
  transition: background-color 0.2s ease;
}

.btn-transactions:hover {
  background-color: #1976d2;
}

.btn-transactions:active {
  background-color: #1565c0;
}
</style>
