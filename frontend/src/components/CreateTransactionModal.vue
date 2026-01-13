<template>
  <div class="modal-overlay" @click.self="closeModal">
    <div class="modal">
      <div class="modal-header">
        <h2>Create New Transaction</h2>
        <button @click="closeModal" class="close-btn">&times;</button>
      </div>

      <form @submit.prevent="handleCreate" class="modal-body create-form">
        <div class="form-group">
          <label for="date">Date:</label>
          <input v-model="formData.date" type="date" id="date" required />
        </div>
        <div class="form-group">
          <label for="client-id">Client ID:</label>
          <input v-model.number="formData.clientId" type="number" id="client-id" required />
        </div>
        <div class="form-group">
          <label for="card-id">Card ID:</label>
          <input v-model.number="formData.cardId" type="number" id="card-id" required />
        </div>
        <div class="form-group">
          <label for="amount">Amount (USD):</label>
          <input v-model.number="formData.amount" type="number" id="amount" step="0.01" required />
        </div>
        <div class="form-group">
          <label for="use-chip">Type:</label>
          <select v-model="formData.useChip" id="use-chip" required>
            <option value="Swipe Transaction">Swipe Transaction</option>
            <option value="Online Transaction">Online Transaction</option>
          </select>
        </div>

        <div class="form-section-title">Merchant Information</div>
        
        <div class="form-group">
          <label for="raw-merchant-id">Raw Merchant ID:</label>
          <input v-model.number="formData.merchant.rawMerchantId" type="number" id="raw-merchant-id" required />
        </div>
        <div class="form-group">
          <label for="merchant-city">City:</label>
          <input v-model="formData.merchant.merchantCity" type="text" id="merchant-city" required :placeholder="formData.useChip === 'Online Transaction' ? 'Must be ONLINE' : ''" />
        </div>
        <div class="form-group">
          <label for="merchant-state">State:</label>
          <input v-model="formData.merchant.merchantState" type="text" id="merchant-state" />
        </div>
        <div class="form-group">
          <label for="merchant-zip">ZIP Code:</label>
          <input v-model.number="formData.merchant.zip" type="number" id="merchant-zip" />
        </div>
        <div class="form-group">
          <label for="merchant-mcc">MCC (Merchant Category Code):</label>
          <input v-model.number="formData.merchant.mcc" type="number" id="merchant-mcc" required />
        </div>

        <div class="form-group">
          <label for="errors">Errors:</label>
          <input v-model="formData.errors" type="text" id="errors" placeholder="Leave empty if no errors" />
        </div>
      </form>

      <div class="modal-footer">
        <button @click="closeModal" class="btn-cancel">Cancel</button>
        <button @click="handleCreate" class="btn-save" :disabled="isCreating">
          {{ isCreating ? 'Creating...' : 'Create Transaction' }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import apiClient from '@/services/apiClient'

const emit = defineEmits<{
  close: []
  created: []
}>()

const isCreating = ref<boolean>(false)

// Initialize form data with empty values
const formData = ref<{
  date: string
  clientId: number
  cardId: number
  amount: number
  useChip: 'Swipe Transaction' | 'Online Transaction'
  merchant: {
    rawMerchantId: number
    merchantCity: string
    merchantState?: string
    zip?: number
    mcc: number
  }
  errors: string
}>({
  date: new Date().toISOString().split('T')[0],
  clientId: 0,
  cardId: 0,
  amount: 0,
  useChip: 'Swipe Transaction',
  merchant: {
    rawMerchantId: 0,
    merchantCity: '',
    merchantState: '',
    zip: undefined,
    mcc: 0,
  },
  errors: '',
})

// Close modal and emit event
const closeModal = (): void => {
  emit('close')
}

// Create new transaction
const handleCreate = async (): Promise<void> => {
  if (!formData.value.date || !formData.value.clientId || !formData.value.cardId || 
      !formData.value.amount || !formData.value.useChip || !formData.value.merchant.rawMerchantId ||
      !formData.value.merchant.merchantCity || !formData.value.merchant.mcc) {
    alert('Please fill in all required fields')
    return
  }

  // Validate transaction type and merchant combination
  if (formData.value.useChip === 'Online Transaction' && formData.value.merchant.merchantCity !== 'ONLINE') {
    alert('Online transactions require a merchant with city = "ONLINE". You entered city: ' + formData.value.merchant.merchantCity)
    return
  }

  isCreating.value = true
  try {
    // Create transaction - backend will find or create the merchant based on these details
    await apiClient.createTransaction({
      date: new Date(formData.value.date).toISOString(),
      clientId: formData.value.clientId,
      cardId: formData.value.cardId,
      amount: formData.value.amount,
      useChip: formData.value.useChip,
      merchant: {
        rawMerchantId: formData.value.merchant.rawMerchantId,
        merchantCity: formData.value.merchant.merchantCity,
        merchantState: formData.value.merchant.merchantState,
        zip: formData.value.merchant.zip,
        mcc: formData.value.merchant.mcc,
      },
      errors: formData.value.errors || undefined,
    })

    emit('created')
    closeModal()
  } catch (error: any) {
    // Try to extract error message from backend response
    const errorMessage = error.response?.data?.errors?.UseChip?.[0] ||
                         error.response?.data?.errors?.Merchant?.[0] ||
                         error.response?.data?.errors?.MerchantCity?.[0] ||
                         error.response?.data?.title ||
                         'Failed to create transaction. Please check your changes and try again.'
    alert(errorMessage)
    console.error('Create error:', error)
  } finally {
    isCreating.value = false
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

.create-form {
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

.form-section-title {
  font-weight: 700;
  color: #333;
  font-size: 13px;
  margin-top: 8px;
  margin-bottom: 12px;
  padding-bottom: 8px;
  border-bottom: 2px solid #4a90e2;
  text-transform: uppercase;
  letter-spacing: 0.5px;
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

.modal-footer {
  padding: 20px;
  border-top: 1px solid #eee;
  display: flex;
  gap: 10px;
  justify-content: flex-end;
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

.btn-cancel:hover {
  background-color: #7f8c8d;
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
</style>
