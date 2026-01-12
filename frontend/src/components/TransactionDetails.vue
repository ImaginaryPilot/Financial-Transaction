<template>
  <div class="modal-overlay" @click.self="closeModal">
    <div class="modal">
      <div class="modal-header">
        <h2>📋 Transaction Details</h2>
        <button @click="closeModal" class="close-btn">&times;</button>
      </div>
      
      <!-- View Mode -->
      <div v-if="!isEditMode" class="modal-body">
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

      <!-- Edit Mode -->
      <form v-else @submit.prevent="handleSave" class="modal-body edit-form">
        <div v-if="errorMessage" class="error-box">
          <strong>Error:</strong> {{ errorMessage }}
        </div>
        
        <div class="form-group">
          <label for="date">Date:</label>
          <input v-model="editDataDate" type="date" id="date" required />
        </div>
        <div class="form-group">
          <label for="client-id">Client ID:</label>
          <input v-model.number="editData.clientId" type="number" id="client-id" required />
        </div>
        <div class="form-group">
          <label for="card-id">Card ID:</label>
          <input v-model.number="editData.cardId" type="number" id="card-id" required />
        </div>
        <div class="form-group">
          <label for="amount">Amount (USD):</label>
          <input v-model.number="editData.amount" type="number" id="amount" step="0.01" required />
        </div>
        <div class="form-group">
          <label for="use-chip">Type:</label>
          <select v-model="editData.useChip" id="use-chip" required>
            <option value="Swipe Transaction">Swipe Transaction</option>
            <option value="Online Transaction">Online Transaction</option>
          </select>
        </div>
        <div class="form-group">
          <label for="merchant-id">Merchant ID:</label>
          <input v-model.number="editData.merchant.id" type="number" id="merchant-id" required />
        </div>
        <div class="form-group">
          <label for="errors">Errors:</label>
          <input v-model="editData.errors" type="text" id="errors" placeholder="Leave empty if no errors" />
        </div>
      </form>
      
      <div class="modal-footer">
        <div v-if="!isEditMode" class="button-group">
          <button @click="enterEditMode" class="btn-edit">✏️ Edit</button>
          <button @click="handleDelete" class="btn-delete" :disabled="isDeleting">
            {{ isDeleting ? 'Deleting...' : '🗑️ Delete' }}
          </button>
        </div>
        <div v-else class="button-group">
          <button @click="cancelEdit" class="btn-cancel" :disabled="isSaving">Cancel</button>
          <button @click="handleSave" class="btn-save" :disabled="isSaving">
            {{ isSaving ? 'Saving...' : '💾 Save' }}
          </button>
        </div>
        <button @click="closeModal" class="btn-close">Close</button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, computed } from 'vue'
import apiClient from '@/services/apiClient'
import currencyConverter from '@/services/currencyConverter'
import { DateFormatter } from '@/utils/dateFormatter'
import type { Transaction } from '@/services/apiClient'

const props = defineProps<{
  transaction: Transaction
  selectedCurrency: string
}>()

const emit = defineEmits<{
  close: []
  deleted: []
  updated: []
}>()

const convertedAmount = ref<string>('')
const isDeleting = ref<boolean>(false)
const isEditMode = ref<boolean>(false)
const isSaving = ref<boolean>(false)
const errorMessage = ref<string>('')

// Initialize edit form data with transaction values
const editData = ref<Transaction>({
  id: props.transaction.id,
  date: props.transaction.date,
  clientId: props.transaction.clientId,
  cardId: props.transaction.cardId,
  amount: props.transaction.amount,
  useChip: props.transaction.useChip,
  merchant: {
    id: props.transaction.merchant.id,
    merchantCity: props.transaction.merchant.merchantCity,
    merchantState: props.transaction.merchant.merchantState,
    zip: props.transaction.merchant.zip,
    mcc: props.transaction.merchant.mcc,
    rawMerchantId: props.transaction.merchant.rawMerchantId,
  },
  errors: props.transaction.errors,
})

// Helper to format date
const formatDate = (dateString: string): string => {
  return DateFormatter.formatDate(dateString)
}

// Helper to convert date to YYYY-MM-DD format for date input
const toDateInputFormat = (dateString: string): string => {
  const date = new Date(dateString)
  return date.toISOString().split('T')[0]
}

// Computed property for date input binding
const editDataDate = computed({
  get: () => toDateInputFormat(editData.value.date),
  set: (newDate: string) => {
    editData.value.date = new Date(newDate).toISOString()
  }
})

// Format amount with currency conversion
const formatAmount = async (): Promise<void> => {
  try {
    let amount = props.transaction.amount
    
    if (props.selectedCurrency !== 'USD') {
      amount = await currencyConverter.convert(props.transaction.amount, 'USD', props.selectedCurrency)
    }
    
    const formatter = new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: props.selectedCurrency,
    })
    
    convertedAmount.value = formatter.format(amount)
  } catch {
    convertedAmount.value = `${props.transaction.amount} ${props.selectedCurrency}`
  }
}

// Initial format on mount
formatAmount()

// Re-format when currency changes
watch(() => props.selectedCurrency, formatAmount)

// Close modal and emit event
const closeModal = (): void => {
  emit('close')
}

// Enter edit mode and populate form with current data
const enterEditMode = (): void => {
  errorMessage.value = ''
  editData.value = {
    id: props.transaction.id,
    date: props.transaction.date,
    clientId: props.transaction.clientId,
    cardId: props.transaction.cardId,
    amount: props.transaction.amount,
    useChip: props.transaction.useChip,
    merchant: {
      id: props.transaction.merchant.id,
      merchantCity: props.transaction.merchant.merchantCity,
      merchantState: props.transaction.merchant.merchantState,
      zip: props.transaction.merchant.zip,
      mcc: props.transaction.merchant.mcc,
      rawMerchantId: props.transaction.merchant.rawMerchantId,
    },
    errors: props.transaction.errors,
  }
  isEditMode.value = true
}

// Cancel edit and return to view mode
const cancelEdit = (): void => {
  errorMessage.value = ''
  isEditMode.value = false
}

// Save changes and send to backend
const handleSave = async (): Promise<void> => {
  isSaving.value = true
  errorMessage.value = ''
  try {
        
    const updatedTransaction = await apiClient.updateTransaction(props.transaction.id, editData.value)
    
    // Update the transaction object in place so the view updates immediately
    props.transaction.clientId = updatedTransaction.clientId
    props.transaction.cardId = updatedTransaction.cardId
    props.transaction.amount = updatedTransaction.amount
    props.transaction.useChip = updatedTransaction.useChip
    props.transaction.errors = updatedTransaction.errors
    props.transaction.merchant = updatedTransaction.merchant
    
    // Re-format the amount with currency conversion
    formatAmount()
    
    emit('updated')
    isEditMode.value = false
  } catch (error: any) {
    if (error.response?.data?.errors) {
      const firstError = Object.values(error.response.data.errors)[0] as string
      errorMessage.value = firstError || 'Failed to update transaction. Please check your changes and try again.'
    } else {
      errorMessage.value = 'Failed to update transaction. Please check your changes and try again.'
    }
    console.error('Update error:', error)
  } finally {
    isSaving.value = false
  }
}

// Delete transaction with confirmation
const handleDelete = async (): Promise<void> => {
  if (!confirm('Are you sure you want to delete this transaction?')) return
  
  isDeleting.value = true
  try {
    await apiClient.deleteTransaction(props.transaction.id)
    emit('deleted')
    closeModal()
  } catch (error) {
    alert('Failed to delete transaction')
  } finally {
    isDeleting.value = false
  }
}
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

.edit-form {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.form-group label {
  font-weight: 600;
  color: #555;
  font-size: 14px;
}

.form-group input,
.form-group select {
  padding: 8px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
  font-family: inherit;
  transition: border-color 0.2s ease;
}

.form-group input:focus,
.form-group select:focus {
  outline: none;
  border-color: #4a90e2;
  box-shadow: 0 0 0 3px rgba(74, 144, 226, 0.1);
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

.error-box {
  padding: 12px !important;
  background-color: #ffe6e6 !important;
  color: #cc0000 !important;
  border-radius: 4px !important;
  margin-bottom: 16px !important;
  border-left: 4px solid #cc0000 !important;
  font-size: 14px !important;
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
  align-items: center;
  flex-wrap: wrap;
}

.button-group {
  display: flex;
  gap: 10px;
}

.btn-edit {
  padding: 8px 16px;
  background-color: #4a90e2;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
}

.btn-edit:hover {
  background-color: #357abd;
}

.btn-save {
  padding: 8px 16px;
  background-color: #27ae60;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
}

.btn-save:hover:not(:disabled) {
  background-color: #229954;
}

.btn-save:disabled {
  background-color: #bdc3c7;
  cursor: not-allowed;
}

.btn-cancel {
  padding: 8px 16px;
  background-color: #95a5a6;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
}

.btn-cancel:hover:not(:disabled) {
  background-color: #7f8c8d;
}

.btn-cancel:disabled {
  background-color: #bdc3c7;
  cursor: not-allowed;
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
</style>
