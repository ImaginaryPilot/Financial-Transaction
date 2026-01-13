<template>
  <div class="modal-overlay" @click.self="closeModal">
    <div class="modal">
      <div class="modal-header">
        <h2>Delete Transactions in Bulk</h2>
        <button @click="closeModal" class="close-btn">&times;</button>
      </div>

      <form @submit.prevent="handleDelete" class="modal-body bulk-delete-form">
        <div class="warning-box">
          <p><strong>Warning:</strong> This action will permanently delete all matching transactions and cannot be undone.</p>
        </div>

        <div class="form-group">
          <label for="client-id">Client ID: <span class="required">*</span></label>
          <input 
            v-model.number="formData.clientId" 
            type="number" 
            id="client-id" 
            placeholder="Enter client ID (required)"
            required 
          />
        </div>

        <div class="form-group">
          <label for="year">Year (optional):</label>
          <select v-model.number="formData.year" id="year">
            <option :value="null">All years</option>
            <option v-for="year in years" :key="year" :value="year">
              {{ year }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="month">Month (optional):</label>
          <select v-model.number="formData.month" id="month">
            <option :value="null">All months</option>
            <option v-for="(monthName, index) in months" :key="index" :value="index + 1">
              {{ monthName }} ({{ index + 1 }})
            </option>
          </select>
        </div>

        <div class="summary-box">
          <p>Will delete all transactions for:</p>
          <ul>
            <li><strong>Client ID:</strong> {{ formData.clientId }}</li>
            <li><strong>Year:</strong> {{ formData.year ? formData.year : 'All years' }}</li>
            <li><strong>Month:</strong> {{ formData.month ? months[formData.month - 1] : 'All months' }}</li>
          </ul>
        </div>
      </form>

      <div class="modal-footer">
        <button @click="closeModal" class="btn-cancel">Cancel</button>
        <button @click="handleDelete" class="btn-delete" :disabled="isDeleting">
          {{ isDeleting ? 'Deleting...' : 'Delete Transactions' }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import apiClient from '@/services/apiClient'
import { DateFormatter } from '@/utils/dateFormatter'

const emit = defineEmits<{
  close: []
  deleted: []
}>()

const isDeleting = ref<boolean>(false)
const months = DateFormatter.getMonths()
const years = DateFormatter.getYearRange()

const formData = ref<{
  clientId: number | null
  year: number | null
  month: number | null
}>({
  clientId: null,
  year: null,
  month: null,
})

// Close modal and emit event
const closeModal = (): void => {
  emit('close')
}

// Delete transactions in bulk
const handleDelete = async (): Promise<void> => {
  if (!formData.value.clientId) {
    alert('Client ID is required')
    return
  }

  // Confirm deletion
  const summary = `Client: ${formData.value.clientId}, Year: ${formData.value.year || 'All'}, Month: ${formData.value.month || 'All'}`
  const confirmed = window.confirm(`Are you sure you want to delete all transactions for:\n\n${summary}?\n\nThis action cannot be undone.`)
  
  if (!confirmed) {
    return
  }

  isDeleting.value = true
  try {
    const result = await apiClient.bulkDeleteTransactions(
      formData.value.clientId,
      formData.value.year ?? undefined,
      formData.value.month ?? undefined
    )
    
    alert(`Successfully deleted ${result.deletedCount} transaction(s)`)
    emit('deleted')
    closeModal()
  } catch (error: any) {
    const errorMessage = error.response?.data?.errors?.ClientId?.[0] ||
                         error.response?.data?.errors?.Year?.[0] ||
                         error.response?.data?.errors?.Month?.[0] ||
                         error.response?.data?.title ||
                         'Failed to delete transactions. Please try again.'
    alert(errorMessage)
    console.error('Delete error:', error)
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
  color: #d32f2f;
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

.bulk-delete-form {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.warning-box {
  background-color: #fff3cd;
  border: 1px solid #ffc107;
  border-radius: 4px;
  padding: 12px;
  margin-bottom: 8px;
}

.warning-box p {
  margin: 0;
  color: #856404;
  font-size: 13px;
  line-height: 1.4;
}

.summary-box {
  background-color: #f5f5f5;
  border: 1px solid #ddd;
  border-radius: 4px;
  padding: 12px;
  margin-top: 12px;
}

.summary-box p {
  margin: 0 0 8px 0;
  color: #555;
  font-size: 13px;
  font-weight: 600;
}

.summary-box ul {
  margin: 0;
  padding-left: 20px;
  list-style: none;
}

.summary-box li {
  color: #666;
  font-size: 13px;
  padding: 4px 0;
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

.required {
  color: #d32f2f;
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
  border-color: #d32f2f;
  box-shadow: 0 0 0 3px rgba(211, 47, 47, 0.1);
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

.btn-delete {
  padding: 8px 16px;
  background-color: #d32f2f;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
  font-weight: 600;
}

.btn-delete:hover:not(:disabled) {
  background-color: #c62828;
}

.btn-delete:disabled {
  background-color: #bdc3c7;
  cursor: not-allowed;
}
</style>
