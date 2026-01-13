<template>
  <div class="search-container">
    <div class="search-box">
      <input 
        v-model.number="merchantId" 
        type="number"
        placeholder="Search by Merchant ID..."
        @keyup.enter="searchMerchant"
        class="search-input"
      />
      <button @click="searchMerchant" :disabled="!merchantId || searching" class="btn-search">
        {{ searching ? 'Searching...' : 'Search' }}
      </button>
    </div>

    <div v-if="error" class="error-message">
      {{ error }}
    </div>

    <div v-if="foundMerchant" class="merchant-result">
      <h3>Merchant Found</h3>
      <div class="merchant-card">
        <div class="card-row">
          <div class="card-field">
            <label>Merchant ID:</label>
            <span>{{ foundMerchant.id }}</span>
          </div>
          <div class="card-field">
            <label>Raw Merchant ID:</label>
            <span>{{ foundMerchant.rawMerchantId }}</span>
          </div>
        </div>

        <div class="card-row">
          <div class="card-field">
            <label>City:</label>
            <span>{{ foundMerchant.merchantCity }}</span>
          </div>
          <div class="card-field">
            <label>State:</label>
            <span>{{ foundMerchant.merchantState || 'N/A' }}</span>
          </div>
        </div>

        <div class="card-row">
          <div class="card-field">
            <label>Zip Code:</label>
            <span>{{ foundMerchant.zip || 'N/A' }}</span>
          </div>
          <div class="card-field">
            <label>MCC:</label>
            <span>{{ foundMerchant.mcc }}</span>
          </div>
        </div>

        <div class="card-actions">
          <button @click="viewTransactions" class="btn-view-transactions">View Transactions</button>
          <button @click="closeMerchantDetails" class="btn-close">Close</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import apiClient, { type Merchant } from '@/services/apiClient'

const merchantId = ref<number | null>(null)
const searching = ref(false)
const error = ref<string | null>(null)
const foundMerchant = ref<Merchant | null>(null)

const emit = defineEmits<{
  viewTransactions: [merchant: Merchant]
}>()

const searchMerchant = async (): Promise<void> => {
  if (!merchantId.value) return

  searching.value = true
  error.value = null
  foundMerchant.value = null

  try {
    const merchant = await apiClient.getMerchant(merchantId.value)
    foundMerchant.value = merchant
  } catch (err: any) {
    if (err.response?.status === 404) {
      error.value = `Merchant not found with ID: ${merchantId.value}`
    } else {
      error.value = 'Error searching for merchant. Please try again.'
    }
  } finally {
    searching.value = false
  }
}

const viewTransactions = (): void => {
  if (foundMerchant.value) {
    emit('viewTransactions', foundMerchant.value)
  }
}

const closeMerchantDetails = (): void => {
  foundMerchant.value = null
  merchantId.value = null
}
</script>

<style scoped>
.search-container {
  margin-bottom: 20px;
}

.search-box {
  display: flex;
  gap: 10px;
  margin-bottom: 15px;
}

.search-input {
  flex: 1;
  padding: 10px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
}

.search-input:focus {
  outline: none;
  border-color: #2196f3;
  box-shadow: 0 0 4px rgba(33, 150, 243, 0.2);
}

.btn-search {
  padding: 10px 20px;
  background-color: #4a90e2;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  font-weight: 600;
  transition: background-color 0.2s ease;
}

.btn-search:hover:not(:disabled) {
  background-color: #357abd;
}

.btn-search:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}

.error-message {
  padding: 12px;
  background-color: #ffebee;
  color: #c62828;
  border: 1px solid #ef5350;
  border-radius: 4px;
  font-size: 14px;
  margin-bottom: 15px;
}

.merchant-result {
  background-color: #f5f5f5;
  border: 1px solid #ddd;
  border-radius: 6px;
  padding: 20px;
  margin-bottom: 20px;
}

.merchant-result h3 {
  margin: 0 0 15px 0;
  color: #333;
  font-size: 16px;
}

.merchant-card {
  background-color: white;
  border: 1px solid #eee;
  border-radius: 4px;
  padding: 15px;
}

.card-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;
  margin-bottom: 15px;
}

.card-row:last-of-type {
  margin-bottom: 20px;
}

.card-field {
  display: flex;
  flex-direction: column;
  gap: 5px;
}

.card-field label {
  font-weight: 600;
  color: #555;
  font-size: 13px;
}

.card-field span {
  color: #333;
  font-size: 14px;
}

.card-actions {
  display: flex;
  gap: 10px;
  border-top: 1px solid #eee;
  padding-top: 15px;
}

.btn-view-transactions {
  flex: 1;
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

.btn-view-transactions:hover {
  background-color: #229954;
}

.btn-view-transactions:active {
  background-color: #1e8449;
}

.btn-close {
  padding: 10px 16px;
  background-color: #95a5a6;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  font-weight: 600;
  transition: background-color 0.2s ease;
}

.btn-close:hover {
  background-color: #7f8c8d;
}

.btn-close:active {
  background-color: #697070;
}
</style>
