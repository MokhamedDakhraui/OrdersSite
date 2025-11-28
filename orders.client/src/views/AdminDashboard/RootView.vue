<script lang="ts" setup>
import router from '@/router'
import { useAuthStore } from '@/stores/auth'
import { mdiFormatListChecks, mdiLogoutVariant, mdiViewDashboardVariantOutline } from '@mdi/js'

const authStore = useAuthStore()

async function logout() {
  await authStore.logout()
  router.replace('/')
}
</script>

<template>
  <v-sheet
    height="100vh"
    class="overflow-hidden"
    style="display: flex; flex-direction: row; justify-content: flex-start"
  >
    <v-navigation-drawer permanent expand-on-hover>
      <v-list class="d-flex flex-column justify-center align-center">
        <v-list-item class="px-2">
          <v-avatar>
            <v-img src="https://xsgames.co/randomusers/assets/avatars/male/47.jpg"></v-img>
          </v-avatar>
        </v-list-item>

        <v-list-item link>
          <v-list-item-title>{{ authStore.user?.username }}</v-list-item-title>
          <v-list-item-subtitle>{{ authStore.user?.email }}</v-list-item-subtitle>
        </v-list-item>
      </v-list>

      <v-divider></v-divider>

      <v-list nav dense>
        <router-link to="/admin-dashboard/" class="menu link">
          <v-list-item link>
            <template #prepend>
              <v-icon :icon="mdiViewDashboardVariantOutline"></v-icon>
            </template>
            <v-list-item-title>Dashboard</v-list-item-title>
          </v-list-item>
        </router-link>

        <router-link to="/admin-dashboard/orders-list" class="menu link">
          <v-list-item link>
            <template #prepend>
              <v-icon :icon="mdiFormatListChecks"></v-icon>
            </template>
            <v-list-item-title>Orders</v-list-item-title>
          </v-list-item>
        </router-link>

        <a href="#" class="menu link" @click.prevent="logout">
          <v-list-item link>
            <template #prepend>
              <v-icon :icon="mdiLogoutVariant"></v-icon>
            </template>
            <v-list-item-title>Log out</v-list-item-title>
          </v-list-item>
        </a>
      </v-list>
    </v-navigation-drawer>

    <v-container fluid>
      <router-view />
    </v-container>
  </v-sheet>
</template>

<style scoped>
.link {
  padding: 0px;
  text-decoration: none;
}
</style>
