<template>
  <div class="currency-selector">
    <div class="selector-wrapper">
      <label for="currency-select">💱 Currency:</label>
      <select
        id="currency-select"
        v-model="selectedCurrency"
        @change="onCurrencyChange"
        class="currency-dropdown"
      >
        <option v-for="currency in currencies" :key="currency" :value="currency">
          {{ currency }}
        </option>
      </select>
    </div>
    
    <div v-if="lastUpdated" class="rate-info">
      <span class="info-text">Rates updated: {{ formatTime(lastUpdated) }}</span>
      <button @click="refreshRates" :disabled="isRefreshing" class="btn-refresh">
        {{ isRefreshing ? 'Refreshing...' : 'Refresh' }}
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import currencyConverter from '../services/currencyConverter'

// Selected currency (default to USD)
const selectedCurrency = ref<string>('USD')

// List of available currencies
const currencies = ref<string[]>([])

// When rates were last updated
const lastUpdated = ref<Date | null>(null)

// Loading indicator for refresh button
const isRefreshing = ref(false)

// Emit event when user selects a different currency
const emit = defineEmits<{
  currencyChange: [currency: string]
}>()

// Handle currency dropdown change
const onCurrencyChange = (): void => {
  emit('currencyChange', selectedCurrency.value)
}

// Refresh exchange rates and update timestamp
const refreshRates = (): void => {
  isRefreshing.value = true
  currencyConverter.clearCache()
  lastUpdated.value = new Date()
  isRefreshing.value = false
}

// Format date to time string
const formatTime = (date: Date): string => {
  return date.toLocaleTimeString()
}

// Load currencies when component mounts
onMounted(() => {
  currencies.value = currencyConverter.getSupportedCurrencies()
  lastUpdated.value = new Date()
})
</script>

<style scoped>
.currency-selector {
  display: flex;
  align-items: center;
  gap: 20px;
  padding: 12px 16px;
  background-color: #f5f5f5;
  border-radius: 6px;
  border: 1px solid #e0e0e0;
}

.selector-wrapper {
  display: flex;
  align-items: center;
  gap: 8px;
}

.selector-wrapper label {
  font-weight: 600;
  color: #555;
  margin: 0;
}

.currency-dropdown {
  padding: 6px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
  cursor: pointer;
  background-color: white;
  font-family: inherit;
  transition: border-color 0.2s ease;
}

.currency-dropdown:hover {
  border-color: #4a90e2;
}

.currency-dropdown:focus {
  outline: none;
  border-color: #4a90e2;
  box-shadow: 0 0 0 2px rgba(74, 144, 226, 0.1);
}

.rate-info {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-left: auto;
}

.info-text {
  font-size: 12px;
  color: #999;
}

.btn-refresh {
  padding: 4px 8px;
  background-color: #4a90e2;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 12px;
  transition: background-color 0.2s ease;
}

.btn-refresh:hover:not(:disabled) {
  background-color: #357abd;
}

.btn-refresh:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}

@media (max-width: 768px) {
  .currency-selector {
    flex-direction: column;
    gap: 12px;
  }

  .rate-info {
    margin-left: 0;
    width: 100%;
  }
}
</style>
