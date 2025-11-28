<script lang="ts" setup>
  import logo from '@/assets/logo.svg'
  import router from '@/router'
  import { useAuthStore } from '@/stores/auth'

  const authStore = useAuthStore()

  async function logout() {
    await authStore.logout()
    router.replace('/')
  }
</script>

<template>
  <v-app-bar color="primary" dark>
    <div class="d-flex align-center">
      <router-link to="/" class="menu">
        <v-img :src="logo"
               alt="Vue Logo"
               width="40"
               height="40"
               class="mr-2"
               transition="scale-transition" />
      </router-link>
    </div>

    <v-spacer></v-spacer>

    <div>
      <v-btn color="primary" outlined :to="{ path: '/' }">
        <span class="menu">Home</span>
      </v-btn>

      <router-link to="/about">
        <v-btn color="primary" outlined>
          <span class="menu">About</span>
        </v-btn>
      </router-link>

      <v-btn v-if="authStore.isAuthenticated"
             color="primary"
             outlined
             :to="{ path: '/admin-dashboard' }">
        <span class="menu">Dashboard</span>
      </v-btn>

      <v-btn v-if="authStore.isAuthenticated" color="primary" outlined @click="logout">
        <span class="menu">Logout</span>
      </v-btn>

      <v-btn v-else color="primary" outlined :to="{ path: '/login' }">
        <span class="menu">Login</span>
      </v-btn>
    </div>
  </v-app-bar>
</template>

<style scoped>
  .menu {
    color: white;
    text-decoration: none;
  }
</style>
