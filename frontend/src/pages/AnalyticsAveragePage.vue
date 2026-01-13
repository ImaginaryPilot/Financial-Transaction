<template>
    <div>
        <div class="header-actions">
            <CurrencySelector @currency-change="onCurrencyChange" />
        </div>
        <div class="filter-panel">
            <div class="filter-header">
                <h3>City Average Transaction Amount</h3>
                <button type="button" class="btn-reset" @click="resetCityAverage">Reset</button>
            </div>

            <form @submit.prevent="fetchCityAverage" class="filter-form">
                <SelectFilter
                    label="City"
                    field-name="city"
                    :model-value="cityFilters.city"
                    :options="cityOptions"
                    null-label="Select city"
                    @update:model-value="cityFilters.city = $event"
                />

                <SelectFilter
                    label="Has Errors"
                    field-name="hasErrors"
                    :model-value="cityFilters.hasErrors"
                    :options="{ 'true': 'With errors', 'false': 'Without errors' }"
                    null-label="All"
                    @update:model-value="cityFilters.hasErrors = $event === 'true' ? true : $event === 'false' ? false : null"
                />

                <SelectFilter
                    label="Online"
                    field-name="isOnline"
                    :model-value="cityFilters.isOnline"
                    :options="{ true: 'Online', false: 'Offline' }"
                    null-label="All"
                    @update:model-value="cityFilters.isOnline = $event === 'true' ? true : $event === 'false' ? false : null"
                />

                <ListFilter
                    label="Year"
                    field-name="year"
                    :model-value="cityFilters.year"
                    :items="years"
                    @update:model-value="cityFilters.year = $event"
                />

                <ListFilter
                    label="Month"
                    field-name="month"
                    :model-value="cityFilters.month"
                    :items="monthIndices"
                    :formatter="i => months[i - 1]"
                    @update:model-value="cityFilters.month = $event"
                />

                <button type="submit" class="btn-apply">Apply Filters</button>
            </form>
        </div>

        <div v-if="loadingCity">Loading...</div>       
            <div v-else-if="cityResults.length" class="table-card">
                <table class="results-table">
                    <thead>
                        <tr>
                        <th>City</th>
                        <th>Year</th>
                        <th>Month</th>
                        <th>Average Amount ({{ selectedCurrency }})</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="r in cityResults" :key="r.city + '-' + r.year + '-' + r.month">
                        <td>{{ r.city }}</td>
                        <td>{{ r.year }}</td>
                        <td>{{ months[r.month - 1] }}</td>
                        <td>{{ getFormattedAmount(r.averageAmount, r.city + '-' + r.year + '-' + r.month) }}</td>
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
import CurrencySelector from '@/components/CurrencySelector.vue'
import currencyConverter from '@/services/currencyConverter'

const isLocal = window.location.hostname === 'localhost'

const apiBase = isLocal
  ? 'http://localhost:8080/analytics'
  : 'https://webeng.digital-lab.dev/analytics'

const ticket = isLocal
  ? ''
  : '9b7bd0121dace33469528d404a869ae7433a6b7037ddb3797d9f9595fa8face3'

interface CityFilters{
    city: string
    hasErrors: boolean | null
    isOnline: boolean | null
    year: number | null
    month: number | null
}

const cityFilters = reactive<CityFilters>({
    city: '',
    hasErrors: null,
    isOnline: null,
    year: null,
    month: null
})

const years = DateFormatter.getYearRange()
const months = DateFormatter.getMonths()
const monthIndices = Array.from({ length: 12 }, (_, i) => i + 1)
const cities = ref<string[]>([])
const loadingCities = ref(false)

const cityOptions = computed(() =>
  Object.fromEntries(cities.value.map(c => [c, c]))
)


interface AverageAmountResponse {
    city: string
    year: number
    month: number
    averageAmount: number
}

const cityResults = ref<AverageAmountResponse[]>([])
const loadingCity = ref(false)

const fetchCityAverage = async () => {
    if(!cityFilters.city) return alert('city is required')
    loadingCity.value = true

    try{
        const query = new URLSearchParams({
            city: cityFilters.city,
            year: cityFilters.year?.toString() || '',
            month: cityFilters.month?.toString() || '',
            hasErrors: cityFilters.hasErrors !== null ? cityFilters.hasErrors.toString() : '',
            isOnline: cityFilters.isOnline !== null ? cityFilters.isOnline.toString() : ''
        })
        if (ticket) query.set('warpgate-ticket', ticket)

        const res = await fetch(`${apiBase}/average?${query.toString()}`)
        cityResults.value = await res.json()
    } 
    catch (err){
        console.error(err)
    }
    finally{
        loadingCity.value = false
    }
}

const resetCityAverage = () => {
    cityFilters.city = ''
    cityFilters.hasErrors = null
    cityFilters.isOnline = null
    cityFilters.year = null
    cityFilters.month = null
    cityResults.value = []
}

// Currency selector
const selectedCurrency = ref<string>('USD')
const convertedAmounts = ref<Map<string, string>>(new Map())

const onCurrencyChange = (currency: string): void => {
  selectedCurrency.value = currency
}

const formatAmount = async (amount: number, currency: string, resultKey: string): Promise<void> => {
  const converted = await currencyConverter.convert(amount, 'USD', currency)
  const formatted = CurrencyFormatter.formatCurrency(converted, currency)
  convertedAmounts.value.set(resultKey, formatted)
}

const getFormattedAmount = (amount: number, resultKey: string): string => {
  const cached = convertedAmounts.value.get(resultKey)
  if (cached) {
    return cached
  }
  // Fallback while loading
  return CurrencyFormatter.formatCurrency(amount, 'USD')
}

// Watch for currency changes and re-convert all amounts
watch(() => selectedCurrency.value, () => {
  convertedAmounts.value.clear()
  cityResults.value.forEach(result => {
    formatAmount(result.averageAmount, selectedCurrency.value, result.city + '-' + result.year + '-' + result.month)
  })
}, { immediate: true })

// Convert amounts when results change
watch(() => cityResults.value, () => {
  convertedAmounts.value.clear()
  cityResults.value.forEach(result => {
    formatAmount(result.averageAmount, selectedCurrency.value, result.city + '-' + result.year + '-' + result.month)
  })
})

const fetchCities = async () => {
  loadingCities.value = true
  try {
    const url = new URL(`${apiBase}/cities`)
    if (ticket) url.searchParams.set('warpgate-ticket', ticket)

    const res = await fetch(url.toString())
    cities.value = await res.json()
  } catch (err) {
    console.error(err)
  } finally {
    loadingCities.value = false
  }
}

onMounted(async () => {
    await fetchCities()
    if(cities.value.length && !cityFilters.city){
        cityFilters.city = cities.value[0]
        fetchCityAverage()
    }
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