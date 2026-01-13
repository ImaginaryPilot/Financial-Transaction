<template>
  <div class="home-page">
    <h2>Welcome to Financial Dashboard</h2>
    <p>Select a section from the navigation above, or search for a transaction by ID.</p>

    <div class="search-container">
      <div class="search-box">
        <input 
          v-model.number="transactionId" 
          type="number"
          placeholder="Enter transaction ID..."
          @keyup.enter="searchTransaction"
          class="search-input"
        />
        <button @click="searchTransaction" :disabled="!transactionId || searching" class="btn-search">
          {{ searching ? 'Searching...' : 'Search' }}
        </button>
      </div>

      <div v-if="error" class="error-message">
        {{ error }}
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { type Transaction } from '@/services/apiClient'
import { useRouter } from 'vue-router'

const isLocal = window.location.hostname === 'localhost'
const apiBase = isLocal
  ? 'http://localhost:8080'
  : 'https://webeng.digital-lab.dev'

const ticket = '9b7bd0121dace33469528d404a869ae7433a6b7037ddb3797d9f9595fa8face3'

const router = useRouter()
const transactionId = ref<number | null>(null)
const searchedTransaction = ref<Transaction | null>(null)
const searching = ref(false)
const error = ref<string | null>(null)

const searchTransaction = async (): Promise<void> => {
  if (!transactionId.value) {
    error.value = 'Please enter a transaction ID'
    return
  }

  searching.value = true
  error.value = null
  searchedTransaction.value = null

  try {
    const res = await fetch(`${apiBase}/transactions/${transactionId.value}?warpgate-ticket=${ticket}`)
    if (!res.ok) {
      if (res.status === 404) {
        error.value = `Transaction with ID ${transactionId.value} not found`
      } else {
        error.value = 'Failed to search transaction. Please try again.'
      }
      return
    }

    router.push({
      path: `/transactions/${transactionId.value}`,
      query: { 'warpgate-ticket': ticket }
    })
  } catch (err: any) {
    if (err.response?.status === 404) {
      error.value = `Transaction with ID ${transactionId.value} not found`
    } else {
      error.value = 'Failed to search transaction. Please try again.'
    }
    console.error('Search error:', err)
  } finally {
    searching.value = false
  }
}
</script>

<style scoped>
.home-page {
  padding: 40px 20px;
  max-width: 800px;
  margin: 0 auto;
}

.home-page h2 {
  margin-bottom: 10px;
  font-size: 28px;
  color: #333;
  text-align: center;
}

.home-page p {
  font-size: 16px;
  color: #666;
  text-align: center;
  margin-bottom: 40px;
}

.search-container {
  margin-top: 30px;
}

.search-box {
  display: flex;
  gap: 10px;
  margin-bottom: 20px;
}

.search-input {
  flex: 1;
  padding: 12px 16px;
  border: 2px solid #ddd;
  border-radius: 4px;
  font-size: 16px;
  transition: border-color 0.2s ease;
}

.search-input:focus {
  outline: none;
  border-color: #4a90e2;
}

.btn-search {
  padding: 12px 24px;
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
  background-color: #bdc3c7;
  cursor: not-allowed;
}

.error-message {
  background-color: #f8d7da;
  border: 1px solid #f5c6cb;
  color: #721c24;
  padding: 12px 16px;
  border-radius: 4px;
  margin-bottom: 20px;
  font-size: 14px;
}

.transaction-result {
  animation: slideIn 0.3s ease;
}

@keyframes slideIn {
  from {
    opacity: 0;
    transform: translateY(-10px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.transaction-result h3 {
  color: #27ae60;
  margin-bottom: 16px;
  font-size: 18px;
}

.transaction-card {
  background: #f9f9f9;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 20px;
}

.card-row {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 16px;
  margin-bottom: 16px;
}

.card-row:last-of-type .card-field {
  margin-bottom: 16px;
}

.card-field {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.card-field.full-width {
  grid-column: 1 / -1;
}

.card-field label {
  font-weight: 600;
  color: #555;
  font-size: 13px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.card-field span {
  color: #333;
  font-size: 15px;
  word-break: break-word;
}

.btn-clear {
  width: 100%;
  padding: 10px 16px;
  background-color: #95a5a6;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
  margin-top: 8px;
}

.btn-clear:hover {
  background-color: #7f8c8d;}
</style>