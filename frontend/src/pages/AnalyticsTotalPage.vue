<template>
    <div>
        <div class="header-actions">
            <CurrencySelector @currency-change="onCurrencyChange" />
        </div>
        <div class="filter-panel">
            <div class="filter-header">
                <h3>State Daily Transaction Amount</h3>
                <button type="button" class="btn-reset" @click="resetStateTotal">Reset</button>
            </div>

            <form @submit.prevent="onStateSubmit" class="filter-form">
                <SelectFilter
                    label="State"
                    field-name="state"
                    :model-value="stateFilters.state"
                    :options="stateOptions"
                    null-label="Select state"
                    @update:model-value="stateFilters.state = $event"
                />

                <SelectFilter
                    label="Has Errors"
                    field-name="hasErrors"
                    :model-value="stateFilters.hasErrors"
                    :options="{ 'true': 'With errors', 'false': 'Without errors' }"
                    null-label="All"
                    @update:model-value="stateFilters.hasErrors = $event === 'true' ? true : $event === 'false' ? false : null"
                />

                <ListFilter
                    label="Year"
                    field-name="year"
                    :model-value="stateFilters.year"
                    :items="years"
                    @update:model-value="stateFilters.year = $event"
                />

                <ListFilter
                    label="Month"
                    field-name="month"
                    :model-value="stateFilters.month"
                    :items="monthIndices"
                    :formatter="i => months[i - 1]"
                    @update:model-value="stateFilters.month = $event"
                />

                <SelectFilter
                  label="Batch Size"
                  field-name="limit"
                  :model-value="stateFilters.limit"
                  :options="{ 10: '10', 20: '20', 50: '50', 100: '100' }"
                  @update:model-value="onLimitChange($event)"
                />

                <button type="submit" class="btn-apply">Apply Filters</button>
            </form>
        </div>

        <PaginationControls
          v-if="stateResults.length"
          :loading="loadingState"
          :current-page="stateFilters.page"
          :page-size="stateFilters.limit"
          :showLimit="false"
          :has-more="hasMore"
          @next="nextPage"
          @previous="previousPage"
        />

        <div v-if="loadingState">Loading...</div>       
            <div v-else-if="stateResults.length" class="table-card">
                <table class="results-table">
                    <thead>
                        <tr>
                        <th>Date</th>
                        <th>Total Amount ({{ selectedCurrency }})</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="r in stateResults" :key="r.date">
                        <td>{{ DateFormatter.formatDate(r.date) }}</td>
                        <td>{{ getFormattedAmount(r.totalAmount, r.date) }}</td>
                        </tr>
                    </tbody>
                </table>
            </div> 
        <div v-else>No results</div>
    </div>
</template>

<script setup lang="ts">
import ListFilter from '@/components/filters/ListFilter.vue'
import SelectFilter from '@/components/filters/SelectFilter.vue'
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { DateFormatter } from '@/utils/dateFormatter'
import { CurrencyFormatter } from '@/utils/currencyFormatter'
import PaginationControls from '@/components/transactions/PaginationControls.vue'
import CurrencySelector from '@/components/CurrencySelector.vue'
import currencyConverter from '@/services/currencyConverter'


const isLocal = window.location.hostname === 'localhost'

const apiBase = isLocal
  ? 'http://localhost:8080/analytics'
  : 'https://webeng.digital-lab.dev/analytics'

const ticket = isLocal
  ? ''
  : '9b7bd0121dace33469528d404a869ae7433a6b7037ddb3797d9f9595fa8face3'

const years = DateFormatter.getYearRange()
const months = DateFormatter.getMonths()
const monthIndices = Array.from({ length: 12 }, (_, i) => i + 1)
const hasMore = ref(true)
const ALLOWED_LIMITS = [10, 20, 50, 100] as const
type PageLimit = typeof ALLOWED_LIMITS[number]

// Currency selector
const selectedCurrency = ref<string>('USD')
const convertedAmounts = ref<Map<string, string>>(new Map())

interface StateFilters{
  state: string
  hasErrors: boolean | null
  year: number | null
  month: number | null
  limit: PageLimit
  page: number
}

const stateFilters = reactive<StateFilters>({
    state: '',
    hasErrors: null,
    year: null,
    month: null,
    limit: 10,
    page: 1
})

const states = ref<string[]>([])
const loadingStates = ref(false)

const stateOptions = computed(() =>
  Object.fromEntries(states.value.map(c => [c, c]))
)

interface TotalAmountResponse {
    state: string
    date: string
    totalAmount: number
}

const stateResults = ref<TotalAmountResponse[]>([])
const loadingState = ref(false)

const fetchStateTotal = async (silent = false) => {
    if (!stateFilters.state) {
      if (!silent) alert('state is required')
      return
    }
    loadingState.value = true

    try{
        const offset = (stateFilters.page - 1) * stateFilters.limit

        const query = new URLSearchParams({
            state: stateFilters.state,
            year: stateFilters.year?.toString() || '',
            month: stateFilters.month?.toString() || '',
            hasErrors: stateFilters.hasErrors !== null ? stateFilters.hasErrors.toString() : '',
            limit: stateFilters.limit.toString(),
            offset: offset.toString()
        })
        if (ticket) query.set('warpgate-ticket', ticket)

        const res = await fetch(`${apiBase}/total?${query.toString()}`)
        const data  = await res.json()
        stateResults.value = data

        hasMore.value = data.length === stateFilters.limit
    } 
    catch (err){
        console.error(err)
    }
    finally{
        loadingState.value = false
    }
}

const resetStateTotal = () => {
    stateFilters.state = ''
    stateFilters.hasErrors = null
    stateFilters.year = null
    stateFilters.month = null
    stateResults.value = []
}

const fetchStates = async () => {
  loadingStates.value = true
  try {
    const url = new URL(`${apiBase}/states`)
    if (ticket) url.searchParams.set('warpgate-ticket', ticket)

    const res = await fetch(url.toString())
    states.value = await res.json()
  } catch (err) {
    console.error(err)
  } finally {
    loadingStates.value = false
  }
}


onMounted(async () => {
    await fetchStates()
    if(states.value.length && !stateFilters.state){
        stateFilters.state = states.value[0]
        fetchStateTotal(true)
    }
})

const onStateSubmit = (e: SubmitEvent) => {
  e.preventDefault()
  stateFilters.page = 1
  fetchStateTotal(false)
}

const nextPage = () => {
  stateFilters.page++
  fetchStateTotal(true)
}

const previousPage = () => {
  if (stateFilters.page > 1) {
    stateFilters.page--
    fetchStateTotal(true)
  }
}

const onLimitChange = (newLimit: number | string) => {
  const limit = Number(newLimit)
  if(!ALLOWED_LIMITS.includes(limit as PageLimit)) return

  stateFilters.limit = limit as PageLimit
  stateFilters.page = 1
  fetchStateTotal(true)
}

const onCurrencyChange = (currency: string): void => {
  selectedCurrency.value = currency
}

const formatAmount = async (amount: number, currency: string, dateKey: string): Promise<void> => {
  const converted = await currencyConverter.convert(amount, 'USD', currency)
  const formatted = CurrencyFormatter.formatCurrency(converted, currency)
  convertedAmounts.value.set(dateKey, formatted)
}

const getFormattedAmount = (amount: number, dateKey: string): string => {
  const cached = convertedAmounts.value.get(dateKey)
  if (cached) {
    return cached
  }
  // Fallback while loading
  return CurrencyFormatter.formatCurrency(amount, 'USD')
}

// Watch for currency changes and re-convert all amounts
watch(() => selectedCurrency.value, () => {
  convertedAmounts.value.clear()
  stateResults.value.forEach(result => {
    formatAmount(result.totalAmount, selectedCurrency.value, result.date)
  })
}, { immediate: true })

// Convert amounts when results change
watch(() => stateResults.value, () => {
  convertedAmounts.value.clear()
  stateResults.value.forEach(result => {
    formatAmount(result.totalAmount, selectedCurrency.value, result.date)
  })
})
</script>

<style scoped>
.header-actions {
  margin-bottom: 20px;
}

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

.filter-form {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 15px;
  margin-bottom: 20px;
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

.table-card {
  background: #fff;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 16px;
  overflow-x: auto;
}

.results-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 14px;
}

.results-table thead th {
  background-color: #f4f6f8;
  color: #555;
  text-align: left;
  font-weight: 600;
  padding: 12px;
  border-bottom: 1px solid #ddd;
  white-space: nowrap;
}

.results-table tbody td {
  padding: 12px;
  border-bottom: 1px solid #eee;
  color: #333;
}

.results-table tbody tr:last-child td {
  border-bottom: none;
}

.results-table tbody td:first-child {
  font-weight: 600;
  color: #4a90e2;
}

</style>