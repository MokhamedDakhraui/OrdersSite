import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import NotFound from '@/components/NotFound.vue'
import { useAuthStore as useAuthStore } from '@/stores/auth'
import LoginView from '@/views/LoginView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/about',
      name: 'about',
      component: () => import('@/views/AboutView.vue'),
    },
    {
      path: '/login',
      name: 'login',
      component: LoginView,
    },
    {
      path: '/admin-dashboard',
      name: 'admin-dashboard',
      component: () => import('@/views/AdminDashboard/RootView.vue'),
      meta: {
        requiresAuth: true
      },
      children: [
        {
          path: "",
          name: 'default-dashboard',
          component: () => import("@/views/AdminDashboard/DefaultContent.vue")
        },
        {
          path: '/admin-dashboard/orders-list',
          name: 'orders-list',
          component: () => import('@/views/AdminDashboard/OrdersList.vue')
        },
      ]
    },
    { path: '/:pathMatch(.*)*', name: 'not-found', component: NotFound },
  ],
})

router.beforeEach((to) => {
  const authStore = useAuthStore();

  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    return '/login';
  }
})

export default router
