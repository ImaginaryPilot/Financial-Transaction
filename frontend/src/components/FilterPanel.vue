<template>
  <div class="filter-panel">
    <div class="filter-header">
      <h3>🔍 Search & Filter Transactions</h3>
      <button @click="resetFilters" class="btn-reset">Reset All Filters</button>
    </div>

    <form @submit.prevent="applyFilters" class="filter-form">
      <div class="filter-group">
        <label for="client-id">Client ID</label>
        <input
          id="client-id"
          v-model.number="filters.clientId"
          type="number"
          placeholder="Enter client ID"
          min="0"
        />
      </div>

      <div class="filter-group">
        <label for="start-date">Start Date</label>
        <input
          id="start-date"
          v-model="filters.startDate"
          type="date"
        />
      </div>

      <div class="filter-group">
        <label for="end-date">End Date</label>
        <input
          id="end-date"
          v-model="filters.endDate"
          type="date"
        />
      </div>

      <div class="filter-group">
        <label for="city">City</label>
        <input
          id="city"
          v-model="filters.city"
          type="text"
          placeholder="Enter city name"
        />
      </div>

      <div class="filter-group">
        <label for="state">State</label>
        <input
          id="state"
          v-model="filters.state"
          type="text"
          placeholder="Enter state code"
          maxlength="2"
          @input="filters.state = filters.state.toUpperCase()"
        />
      </div>

\      <div class="filter-group">
        <label for="amount-min">Min Amount</label>
        <input
          id="amount-min"
          v-model.number="filters.amountMin"
          type="number"
          placeholder="0.00"
          step="0.01"
          min="0"
        />
      </div>

      <div class="filter-group">
        <label for="amount-max">Max Amount</label>
        <input
          id="amount-max"
          v-model.number="filters.amountMax"
          type="number"
          placeholder="9999.99"
          step="0.01"
          min="0"
        />
      </div>

      <div class="filter-group">
        <label for="transaction-type">Transaction Type</label>
        <select id="transaction-type" v-model="filters.transactionType">
          <option value="">All Types</option>
          <option value="Swipe Transaction">Swipe Transaction</option>
          <option value="Online Transaction">Online Transaction</option>
        </select>
      </div>

      <button type="submit" class="btn-apply">Apply Filters</button>
    </form>

    <div v-if="activeFilterCount > 0" class="active-filters">
      <span class="filter-badge">{{ activeFilterCount }} filter{{ activeFilterCount !== 1 ? 's' : '' }} active</span>
      <div class="filter-tags">
        <span v-if="filters.clientId" class="tag">Client: {{ filters.clientId }} <button @click="clearFilter('clientId')">&times;</button></span>
        <span v-if="filters.startDate" class="tag">From: {{ filters.startDate }} <button @click="clearFilter('startDate')">&times;</button></span>
        <span v-if="filters.endDate" class="tag">To: {{ filters.endDate }} <button @click="clearFilter('endDate')">&times;</button></span>
        <span v-if="filters.city" class="tag">City: {{ filters.city }} <button @click="clearFilter('city')">&times;</button></span>
        <span v-if="filters.state" class="tag">State: {{ filters.state }} <button @click="clearFilter('state')">&times;</button></span>
        <span v-if="filters.amountMin" class="tag">Min: ${{ filters.amountMin }} <button @click="clearFilter('amountMin')">&times;</button></span>
        <span v-if="filters.amountMax" class="tag">Max: ${{ filters.amountMax }} <button @click="clearFilter('amountMax')">&times;</button></span>
        <span v-if="filters.transactionType" class="tag">{{ filters.transactionType }} <button @click="clearFilter('transactionType')">&times;</button></span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'

// Shape of all possible filter fields
export interface FilterOptions {
  clientId: number | null
  startDate: string
  endDate: string
  city: string
  state: string
  amountMin: number | null
  amountMax: number | null
  transactionType: string
}

// Optional loading prop
// const props = withDefaults(
//   defineProps<{
//     loading?: boolean
//   }>(),
//   {
//     loading: false,
//   }
// )

// Send filter data and reset events to parent
const emit = defineEmits<{
  apply: [filters: FilterOptions]
  reset: []
}>()

// Holds current filter values
const filters = ref<FilterOptions>({
  clientId: null,
  startDate: '',
  endDate: '',
  city: '',
  state: '',
  amountMin: null,
  amountMax: null,
  transactionType: '',
})

// Count how many filters user has set
const activeFilterCount = computed(() => {
  const isClientIdActive = filters.value.clientId !== null && filters.value.clientId !== 0
  const isStartDateActive = filters.value.startDate !== ''
  const isEndDateActive = filters.value.endDate !== ''
  const isCityActive = filters.value.city !== ''
  const isStateActive = filters.value.state !== ''
  const isAmountMinActive = filters.value.amountMin !== null && filters.value.amountMin !== 0
  const isAmountMaxActive = filters.value.amountMax !== null && filters.value.amountMax !== 0
  const isTypeActive = filters.value.transactionType !== ''

  return [
    isClientIdActive,
    isStartDateActive,
    isEndDateActive,
    isCityActive,
    isStateActive,
    isAmountMinActive,
    isAmountMaxActive,
    isTypeActive,
  ].filter(Boolean).length
})

// Send filters to parent component
const applyFilters = (): void => {
  emit('apply', filters.value)
}

// Clear all filters and notify parent
const resetFilters = (): void => {
  filters.value = {
    clientId: null,
    startDate: '',
    endDate: '',
    city: '',
    state: '',
    amountMin: null,
    amountMax: null,
    transactionType: '',
  }
  emit('reset')
}

// Remove a single filter and reapply
const clearFilter = (key: keyof FilterOptions): void => {
  const isNumberField = key === 'clientId' || key === 'amountMin' || key === 'amountMax'

  if (isNumberField) {
    filters.value[key] = null
  } else {
    filters.value[key] = ''
  }

  applyFilters()
}
</script>

<style scoped>
.filter-panel {
  background: #f9f9f9;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 20px;
  margin-bottom: 30px;
}

.filter-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  gap: 12px;
}

.filter-header h3 {
  margin: 0;
  color: #333;
  font-size: 16px;
  flex: 1;
}

.btn-reset {
  padding: 6px 12px;
  background-color: #999;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 12px;
  transition: background-color 0.2s ease;
  white-space: nowrap;
}

.btn-reset:hover {
  background-color: #666;
}

.filter-form {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 15px;
  margin-bottom: 20px;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.filter-group label {
  font-weight: 600;
  color: #555;
  font-size: 13px;
}

.filter-group input,
.filter-group select {
  padding: 8px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
  font-family: inherit;
  transition: border-color 0.2s ease;
}

.filter-group input:focus,
.filter-group select:focus {
  outline: none;
  border-color: #4a90e2;
  box-shadow: 0 0 0 2px rgba(74, 144, 226, 0.1);
}

.btn-apply {
  grid-column: 1 / -1;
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

.btn-apply:hover {
  background-color: #357abd;
}

.active-filters {
  margin-top: 20px;
  padding-top: 15px;
  border-top: 1px solid #ddd;
}

.filter-badge {
  display: inline-block;
  background-color: #4a90e2;
  color: white;
  padding: 4px 10px;
  border-radius: 4px;
  font-size: 12px;
  font-weight: 600;
  margin-bottom: 10px;
}

.filter-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.tag {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  background-color: #e8f0ff;
  color: #4a90e2;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 13px;
}

.tag button {
  background: none;
  border: none;
  color: #4a90e2;
  cursor: pointer;
  font-size: 16px;
  padding: 0;
  display: inline-flex;
  align-items: center;
  transition: color 0.2s ease;
}

.tag button:hover {
  color: #357abd;
}
</style>
