<template>
  <div class="filter-panel">
    <div class="filter-header">
      <h3>🔍 Search & Filter Transactions</h3>
      <button @click="handleReset" class="btn-reset">Reset All Filters</button>
    </div>

    <form @submit.prevent="handleApply" class="filter-form">
      <!-- Client ID Filter -->
      <NumericFilter 
        label="Client ID"
        field-name="clientId"
        :model-value="filters.clientId ?? ''"
        input-type="number"
        placeholder="Enter client ID"
        :min="0"
        @update:model-value="filters.clientId = $event === '' ? null : Number($event)"
      />

      <!-- Date Filters -->
      <ListFilter 
        label="Year"
        field-name="year"
        :model-value="filters.year"
        :items="years"
        @update:model-value="filters.year = $event"
      />
      
      <ListFilter 
        label="Month"
        field-name="month"
        :model-value="filters.month"
        :items="monthIndices"
        :formatter="(i) => months[i - 1]"
        @update:model-value="filters.month = $event"
      />
      
      <ListFilter 
        label="Day"
        field-name="day"
        :model-value="filters.day"
        :items="days"
        @update:model-value="filters.day = $event"
      />

      <!-- Card ID Filter -->
      <NumericFilter 
        label="Card ID"
        field-name="cardId"
        :model-value="filters.cardId ?? ''"
        input-type="number"
        placeholder="Enter card ID"
        :min="0"
        @update:model-value="filters.cardId = $event === '' ? null : Number($event)"
      />

      <!-- Errors Filter -->
      <SelectFilter 
        label="Errors"
        field-name="hasErrors"
        :model-value="filters.hasErrors"
        :options="{ 'true': 'With errors', 'false': 'Without errors' }"
        null-label="All"
        @update:model-value="filters.hasErrors = typeof $event === 'string' ? ($event === 'true' ? true : false) : $event"
      />

      <!-- Online Filter -->
      <SelectFilter 
        label="Online"
        field-name="isOnline"
        :model-value="filters.isOnline"
        :options="{ 'true': 'Online', 'false': 'Non-online' }"
        null-label="All"
        @update:model-value="filters.isOnline = typeof $event === 'string' ? ($event === 'true' ? true : false) : $event"
      />

      <!-- City Filter -->
      <TextFilter 
        label="City"
        field-name="city"
        :model-value="filters.city"
        placeholder="Enter city name"
        @update:model-value="filters.city = $event"
      />

      <!-- Order By Filter -->
      <SelectFilter 
        label="Order By"
        field-name="orderBy"
        :model-value="filters.orderBy"
        :options="{ 'Date': 'Date', 'Amount': 'Amount', 'ClientId': 'Client ID', 'CardId': 'Card ID', 'MerchantId': 'Merchant ID' }"
        null-label="None"
        @update:model-value="filters.orderBy = $event === 'None' ? null : $event"
      />

      <!-- Order Direction Filter -->
      <SelectFilter 
        label="Order Direction"
        field-name="orderDir"
        :model-value="filters.orderDir"
        :options="{ 'Asc': 'Ascending', 'Desc': 'Descending' }"
        null-label="None"
        @update:model-value="filters.orderDir = $event === 'None' ? null : $event"
      />

      <button type="submit" class="btn-apply">Apply Filters</button>
    </form>

    <!-- Active Filters Display -->
    <ActiveFiltersBadge :active-filter-count="activeFilterCount">
      <FilterTag 
        v-if="filters.clientId"
        :label="`Client: ${filters.clientId}`"
        @clear="clearFilter('clientId')"
      />
      <FilterTag 
        v-if="filters.year || filters.month || filters.day"
        :label="`Date: ${selectedDateDisplay}`"
        @clear="clearDate"
      />
      <FilterTag 
        v-if="filters.city"
        :label="`City: ${filters.city}`"
        @clear="clearFilter('city')"
      />
      <FilterTag 
        v-if="filters.cardId"
        :label="`Card: ${filters.cardId}`"
        @clear="clearFilter('cardId')"
      />
      <FilterTag 
        v-if="filters.hasErrors !== null"
        :label="`Errors: ${filters.hasErrors ? 'With' : 'Without'}`"
        @clear="clearFilter('hasErrors')"
      />
      <FilterTag 
        v-if="filters.isOnline !== null"
        :label="`Online: ${filters.isOnline ? 'Online' : 'Non-online'}`"
        @clear="clearFilter('isOnline')"
      />
      <FilterTag 
        v-if="filters.orderBy && filters.orderBy !== 'Date'"
        :label="`Order: ${filters.orderBy} ${filters.orderDir === 'Desc' ? '↓' : '↑'}`"
        @clear="clearOrdering"
      />
      <FilterTag 
        v-if="filters.orderBy === 'Date' && filters.orderDir && filters.orderDir !== 'Asc'"
        :label="`Order: ${filters.orderBy} ${filters.orderDir === 'Desc' ? '↓' : '↑'}`"
        @clear="clearOrdering"
      />
    </ActiveFiltersBadge>
  </div>
</template>

<script setup lang="ts">
import { useFilters, type FilterOptions } from '../composables/useFilters'
import { DateFormatter } from '../utils/dateFormatter'
import NumericFilter from './filters/NumericFilter.vue'
import TextFilter from './filters/TextFilter.vue'
import SelectFilter from './filters/SelectFilter.vue'
import ListFilter from './filters/ListFilter.vue'
import ActiveFiltersBadge from './filters/ActiveFiltersBadge.vue'
import FilterTag from './filters/FilterTag.vue'

// Use filter composable
const {
  filters,
  activeFilterCount,
  resetFilters,
  clearFilter,
  clearDate,
  clearOrdering,
  selectedDateDisplay,
} = useFilters()

// Send filter data and reset events to parent
const emit = defineEmits<{
  apply: [filters: FilterOptions]
  reset: []
}>()

// Helper lists using DateFormatter utility
const years = DateFormatter.getYearRange()
const months = DateFormatter.getMonths()
const monthIndices = Array.from({ length: 12 }, (_, i) => i + 1)
const days = DateFormatter.getDays()

// Send filters to parent component
const handleApply = (): void => {
  // If orderBy is "None", set it to default Date/Asc
  const appliedFilters = { ...filters.value }
  if (appliedFilters.orderBy === null || appliedFilters.orderBy === 'None') {
    appliedFilters.orderBy = 'Date'
    appliedFilters.orderDir = 'Asc'
  }
  emit('apply', appliedFilters)
}

// Clear all filters and notify parent
const handleReset = (): void => {
  resetFilters()
  emit('reset')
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
