<template>
  <div class="modal-overlay" @click.self="closeModal">
    <div class="modal">
      <div class="modal-header">
        <h2>📋 Transaction Details</h2>
        <button @click="closeModal" class="close-btn">&times;</button>
      </div>
      
      <div class="modal-body">
        <div class="detail-row">
          <label>ID:</label>
          <span>{{ transaction.id }}</span>
        </div>
        <div class="detail-row">
          <label>Date:</label>
          <span>{{ formatDate(transaction.date) }}</span>
        </div>
        <div class="detail-row">
          <label>Client ID:</label>
          <span>{{ transaction.clientId }}</span>
        </div>
        <div class="detail-row">
          <label>Card ID:</label>
          <span>{{ transaction.cardId }}</span>
        </div>
        <div class="detail-row">
          <label>Amount ({{ selectedCurrency }}):</label>
          <span class="amount">{{ convertedAmount }}</span>
        </div>
        <div class="detail-row">
          <label>Type:</label>
          <span>{{ transaction.useChip }}</span>
        </div>
        <div class="detail-row">
          <label>Merchant City:</label>
          <span>{{ transaction.merchant.merchantCity }}</span>
        </div>
        <div class="detail-row">
          <label>State:</label>
          <span>{{ transaction.merchant.merchantState || 'Online' }}</span>
        </div>
        <div class="detail-row">
          <label>MCC:</label>
          <span>{{ transaction.merchant.mcc }}</span>
        </div>
        <div v-if="transaction.errors" class="detail-row error-row">
          <label>Errors:</label>
          <span class="error-text">{{ transaction.errors }}</span>
        </div>
      </div>
      
      <div class="modal-footer">
        <button @click="handleDelete" class="btn-delete" :disabled="isDeleting">
          {{ isDeleting ? 'Deleting...' : '🗑️ Delete' }}
        </button>
        <button @click="closeModal" class="btn-close">Close</button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { type Transaction } from '../services/apiClient'
import apiClient from '../services/apiClient'
import currencyConverter from '../services/currencyConverter'

// Transaction data and selected currency
const props = defineProps<{
  transaction: Transaction
  selectedCurrency?: string
}>()

// Emit close event to parent
const emit = defineEmits<{
  close: []
  deleted: []
}>()

// Converted amount in selected currency
const convertedAmount = ref<string>('$0.00')
const isDeleting = ref(false)

// Close modal and emit event
const closeModal = (): void => {
  emit('close')
}

// Format date string to readable format
const formatDate = (dateString: string): string => {
  return new Date(dateString).toLocaleString()
}

// Convert amount to selected currency and format
const formatAmount = async (amount: number): Promise<string> => {
  const currency = props.selectedCurrency || 'USD'
  const converted = await currencyConverter.convert(amount, 'USD', currency)
  return currencyConverter.formatCurrency(converted, currency)
}

// Handle delete transaction
const handleDelete = async (): Promise<void> => {
  if (!confirm(`Are you sure you want to delete transaction #${props.transaction.id}? This action cannot be undone.`)) {
    return
  }

  isDeleting.value = true
  try {
    await apiClient.deleteTransaction(props.transaction.id)
    emit('deleted')
    closeModal()
  } catch (error) {
    alert('Failed to delete transaction. Please try again.')
    console.error('Delete error:', error)
  } finally {
    isDeleting.value = false
  }
}

// Watch for currency changes and update converted amount
watch(() => props.selectedCurrency, async () => {
  convertedAmount.value = await formatAmount(props.transaction.amount)
})

// Initialize converted amount when component mounts
onMounted(async () => {
  convertedAmount.value = await formatAmount(props.transaction.amount)
})
</script>

<style scoped>
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.modal {
  background: white;
  border-radius: 8px;
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.2);
  max-width: 500px;
  width: 90%;
  max-height: 80vh;
  overflow-y: auto;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px;
  border-bottom: 1px solid #eee;
}

.modal-header h2 {
  margin: 0;
  font-size: 18px;
}

.close-btn {
  background: none;
  border: none;
  font-size: 28px;
  cursor: pointer;
  color: #999;
  padding: 0;
  width: 30px;
  height: 30px;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: color 0.2s ease;
}

.close-btn:hover {
  color: #333;
}

.modal-body {
  padding: 20px;
}

.detail-row {
  display: flex;
  justify-content: space-between;
  padding: 10px 0;
  border-bottom: 1px solid #f0f0f0;
}

.detail-row label {
  font-weight: 600;
  color: #555;
  min-width: 120px;
}

.detail-row span {
  color: #333;
  word-break: break-word;
  text-align: right;
}

.amount {
  font-weight: 600;
  color: #4a90e2;
}

.error-row {
  background-color: #ffe6e6;
}

.error-text {
  color: #cc0000;
}

.modal-footer {
  padding: 20px;
  border-top: 1px solid #eee;
  display: flex;
  gap: 12px;
  justify-content: flex-end;
}

.btn-close {
  padding: 8px 16px;
  background-color: #4a90e2;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
}

.btn-close:hover {
  background-color: #357abd;
}

.btn-delete {
  padding: 8px 16px;
  background-color: #e74c3c;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
}

.btn-delete:hover:not(:disabled) {
  background-color: #c0392b;
}

.btn-delete:disabled {
  background-color: #bdc3c7;
  cursor: not-allowed;
}

.btn-close:hover {
  background-color: #357abd;
}
</style>
