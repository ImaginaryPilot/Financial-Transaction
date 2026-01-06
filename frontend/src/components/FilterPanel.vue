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
        <label for="date-year">Year</label>
        <select id="date-year" v-model.number="filters.year">
          <option :value="null">Any</option>
          <option v-for="y in years" :key="y" :value="y">{{ y }}</option>
        </select>
      </div>

      <div class="filter-group">
        <label for="date-month">Month</label>
        <select id="date-month" v-model.number="filters.month">
          <option :value="null">Any</option>
          <option v-for="(m, i) in months" :key="i" :value="i+1">{{ m }}</option>
        </select>
      </div>

      <div class="filter-group">
        <label for="date-day">Day</label>
        <select id="date-day" v-model.number="filters.day">
          <option :value="null">Any</option>
          <option v-for="d in days" :key="d" :value="d">{{ d }}</option>
        </select>
      </div>

      <div class="filter-group">
        <label for="card-id">Card ID</label>
        <input id="card-id" v-model.number="filters.cardId" type="number" placeholder="Enter card ID" min="0" />
      </div>

      <div class="filter-group">
        <label for="merchant-id">Merchant ID</label>
        <input id="merchant-id" v-model.number="filters.merchantId" type="number" placeholder="Enter merchant ID" min="0" />
      </div>

      <div class="filter-group">
        <label for="has-errors">Errors</label>
        <select id="has-errors" v-model="filters.hasErrors">
          <option :value="null">All</option>
          <option :value="true">With errors</option>
          <option :value="false">Without errors</option>
        </select>
      </div>

      <div class="filter-group">
        <label for="is-online">Online</label>
        <select id="is-online" v-model="filters.isOnline">
          <option :value="null">All</option>
          <option :value="true">Online</option>
          <option :value="false">Non-online</option>
        </select>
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


      <!-- Removed State, Amount, and Transaction Type filters per requirements -->

      <button type="submit" class="btn-apply">Apply Filters</button>
    </form>

    <div v-if="activeFilterCount > 0" class="active-filters">
      <span class="filter-badge">{{ activeFilterCount }} filter{{ activeFilterCount !== 1 ? 's' : '' }} active</span>
      <div class="filter-tags">
        <span v-if="filters.clientId" class="tag">Client: {{ filters.clientId }} <button @click="clearFilter('clientId')">&times;</button></span>
        <span v-if="filters.year || filters.month || filters.day" class="tag">Date: {{ selectedDateDisplay }} <button @click="clearDate">&times;</button></span>
        <span v-if="filters.city" class="tag">City: {{ filters.city }} <button @click="clearFilter('city')">&times;</button></span>
        <span v-if="filters.cardId" class="tag">Card: {{ filters.cardId }} <button @click="clearFilter('cardId')">&times;</button></span>
        <span v-if="filters.merchantId" class="tag">Merchant: {{ filters.merchantId }} <button @click="clearFilter('merchantId')">&times;</button></span>
        <span v-if="filters.hasErrors !== null" class="tag">Errors: {{ filters.hasErrors ? 'With' : 'Without' }} <button @click="clearFilter('hasErrors')">&times;</button></span>
        <span v-if="filters.isOnline !== null" class="tag">Online: {{ filters.isOnline ? 'Online' : 'Non-online' }} <button @click="clearFilter('isOnline')">&times;</button></span>
        <span v-if="filters.state" class="tag">State: {{ filters.state }} <button @click="clearFilter('state')">&times;</button></span>
        <span v-if="filters.amountMin" class="tag">Min: ${{ filters.amountMin }} <button @click="clearFilter('amountMin')">&times;</button></span>
        <span v-if="filters.amountMax" class="tag">Max: ${{ filters.amountMax }} <button @click="clearFilter('amountMax')">&times;</button></span>
        <span v-if="filters.transactionType" class="tag">{{ filters.transactionType }} <button @click="clearFilter('transactionType')">&times;</button></span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue'

// Shape of all possible filter fields
export interface FilterOptions {
  clientId: number | null
  year: number | null
  month: number | null
  day: number | null
  cardId: number | null
  merchantId: number | null
  hasErrors: boolean | null
  isOnline: boolean | null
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
  year: null,
  month: null,
  day: null,
  cardId: null,
  merchantId: null,
  hasErrors: null,
  isOnline: null,
  city: '',
  state: '',
  amountMin: null,
  amountMax: null,
  transactionType: '',
})

// Count how many filters user has set
const activeFilterCount = computed(() => {
  const isClientIdActive = filters.value.clientId !== null && filters.value.clientId !== 0
  const isYearActive = filters.value.year !== null
  const isMonthActive = filters.value.month !== null
  const isDayActive = filters.value.day !== null
  const isCardIdActive = filters.value.cardId !== null && filters.value.cardId !== 0
  const isMerchantIdActive = filters.value.merchantId !== null && filters.value.merchantId !== 0
  const isErrorsActive = filters.value.hasErrors !== null
  const isOnlineActive = filters.value.isOnline !== null
  const isCityActive = filters.value.city !== ''
  const isStateActive = filters.value.state !== ''
  const isAmountMinActive = filters.value.amountMin !== null && filters.value.amountMin !== 0
  const isAmountMaxActive = filters.value.amountMax !== null && filters.value.amountMax !== 0
  const isTypeActive = filters.value.transactionType !== ''

  return [
    isClientIdActive,
    isYearActive,
    isMonthActive,
    isDayActive,
    isCardIdActive,
    isMerchantIdActive,
    isErrorsActive,
    isOnlineActive,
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
    year: null,
    month: null,
    day: null,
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
  const stringFields: Array<keyof FilterOptions> = ['city', 'state', 'transactionType']

  if (stringFields.includes(key)) {
    filters.value[key] = '' as any
  } else {
    filters.value[key] = null as any
  }

  applyFilters()
}

const clearDate = (): void => {
  filters.value.year = null
  filters.value.month = null
  filters.value.day = null
  applyFilters()
}

// Helper lists for selects
const years = Array.from({ length: 151 }, (_, i) => 1950 + i) // 1950..2100
const months = ['January','February','March','April','May','June','July','August','September','October','November','December']
const days = Array.from({ length: 31 }, (_, i) => i + 1)

// UI constraints: when Month is chosen without Year, default Year to current year.
watch(() => filters.value.month, (newMonth) => {
  if (newMonth != null && filters.value.year == null) {
    filters.value.year = new Date().getFullYear()
  }
})

// When Day is chosen, ensure Month and Year are set (default to current month/year if missing)
watch(() => filters.value.day, (newDay) => {
  if (newDay != null) {
    if (filters.value.month == null) filters.value.month = new Date().getMonth() + 1
    if (filters.value.year == null) filters.value.year = new Date().getFullYear()
  }
})

const selectedDateDisplay = computed(() => {
  const y = filters.value.year
  const m = filters.value.month
  const d = filters.value.day
  if (!y && !m && !d) return 'Any'
  const parts = [] as string[]
  if (y) parts.push(String(y))
  if (m) parts.push(String(m).padStart(2, '0'))
  if (d) parts.push(String(d).padStart(2, '0'))
  return parts.join('-')
})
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
