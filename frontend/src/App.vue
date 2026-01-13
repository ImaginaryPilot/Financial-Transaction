<template>
  <div id="app" class="container">
    <header>
      <h1>Financial Transactions</h1>
      <p>Analyze financial transaction data across 3 years</p>

      <nav class="navbar">
        <RouterLink to="/" class="nav-link" :class="{active: $route.path === '/'}">Home</RouterLink>
        <RouterLink to="/transactions" class="nav-link" :class="{active: $route.path === '/transactions'}">Transactions</RouterLink>
        <RouterLink to="/analytics" class="nav-link" :class="{active: $route.path === '/analytics'}">Analytics</RouterLink>
        <RouterLink to="/merchants" class="nav-link" :class="{active: $route.path === '/merchants'}">Merchants</RouterLink>
      </nav>
    </header>
    <main>
      <RouterView />
    </main>
  </div>
</template>

<script setup lang="ts">
import { RouterLink, RouterView, useRoute } from 'vue-router';
const $route = useRoute()
</script>

<style scoped>
#app {
  font-family: Arial, sans-serif;
  margin: 0 auto;
  padding: 20px;
}

header {
  background-color: #f5f5f5;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 30px;
  text-align: center;
}

h1 {
  margin: 0 0 10px 0;
  color: #333;
}

p {
  margin: 0;
  color: #666;
}

.navbar {
  display: flex;
  justify-content: center;
  gap: 15px;
  flex-wrap: wrap;
}

.nav-link {
  padding: 8px 16px;
  border-radius: 6px;
  background-color: #e0e0e0;
  color: #333;
  text-decoration: none;
  font-weight: 600;
  transition: background-color 0.2s, color 0.2s;
}

.nav-link:hover {
  background-color: #4a90e2;
  color: white;
}

.nav-link.active {
  background-color: #4a90e2;
  color: white;
}

main {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}
</style>
