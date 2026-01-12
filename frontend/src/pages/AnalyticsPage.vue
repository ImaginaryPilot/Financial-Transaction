<template>
  <div>
    <h1>Analytics</h1>

    <!-- City Average Section-->
    <section class="analytics-section">
        <h2>City Average Transaction Amount</h2>

        <form @submit.prevent="fetchCityAverage" class="filter-panel">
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

            <div class="filter-actions">
                <button type="submit" class="btn-apply">Apply</button>
                <button type="button" @click="resetCityAverage" class="btn-reset">Reset</button>
            </div>
        </form>

        <div v-if="loadingCity">Loading...</div>
            <table v-else-if="cityResults.length > 0" class="results-table">
            <thead>
                <tr>
                <th>City</th>
                <th>Year</th>
                <th>Month</th>
                <th>Average Amount</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="r in cityResults" :key="r.city + '-' + r.year + '-' + r.month">
                <td>{{ r.city }}</td>
                <td>{{ r.year }}</td>
                <td>{{ months[r.month - 1] }}</td>
                <td>{{ r.averageAmount.toFixed(2) }}</td>
                </tr>
            </tbody>
            </table>

        <div v-else>No results</div>
    </section>

  </div>
</template>

<script setup lang="ts">
import FilterPanel from '@/components/FilterPanel.vue'
import TextFilter from '@/components/filters/TextFilter.vue'
import ListFilter from '@/components/filters/ListFilter.vue'
import SelectFilter from '@/components/filters/SelectFilter.vue'
import { computed, onMounted, reactive, ref } from 'vue'
import { DateFormatter } from '@/utils/dateFormatter'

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
        const res = await fetch(`http://localhost:3001/analytics/average?${query.toString()}`)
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

onMounted(async () => {
    loadingCities.value = true
    const res = await fetch(`http://localhost:3001/analytics/cities`)
    cities.value = await res.json()
    loadingCities.value = false

    if(cities.value.length && !cityFilters.city){
        cityFilters.city = cities.value[0]
        fetchCityAverage()
    }
})

</script>
