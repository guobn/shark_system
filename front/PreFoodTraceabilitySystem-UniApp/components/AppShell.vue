<template>
  <view class="app-shell">
    <view class="app-shell__main">
      <view class="app-shell__sidebar">
        <view class="app-shell__profile">
          <view class="app-shell__avatar">{{ avatarText }}</view>
          <view class="app-shell__profile-info">
            <view class="app-shell__profile-name">{{ currentUser.account || '用户' }}</view>
            <view class="app-shell__profile-role">{{ roleText }}</view>
          </view>
        </view>

        <view
          v-for="item in visibleMenus"
          :key="item.url"
          :class="['app-shell__nav-item', { 'app-shell__nav-item--active': item.url === currentPath }]"
          @click="navigate(item.url)"
        >
          <text class="app-shell__nav-icon">{{ item.icon }}</text>
          <text class="app-shell__nav-label">{{ item.label }}</text>
        </view>
      </view>

      <view class="app-shell__content">
        <view class="app-shell__header-wrap">
          <view class="app-shell__header">
            <view class="app-shell__system">基于区块链的预制菜溯源系统</view>
            <view class="app-shell__header-actions">
              <text class="app-shell__header-link" @click="goDashboard">首页</text>
              <text class="app-shell__header-link" @click="goProfile">个人中心</text>
              <text class="app-shell__header-link">角色：{{ roleText }}</text>
              <text class="app-shell__header-link app-shell__header-link--danger" @click="logout">退出</text>
            </view>
          </view>
        </view>

        <scroll-view scroll-y class="app-shell__workspace">
          <slot />
        </scroll-view>

        <view class="app-shell__footer">
          版权所有 © 2026 基于区块链的预制菜溯源系统毕业设计项目
        </view>
      </view>
    </view>
  </view>
</template>

<script setup>
import { computed, reactive, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { menuList, roleMap, roleHomeMap } from '../utils/navigation'

const currentUser = reactive(uni.getStorageSync('currentUser') || {})
const currentPath = ref('')

const roleText = computed(() => roleMap[currentUser.role] || '未识别角色')
const visibleMenus = computed(() => menuList.filter((item) => item.roles.includes(currentUser.role)))
const avatarText = computed(() => {
  const account = currentUser.account || 'U'
  return String(account).slice(0, 1).toUpperCase()
})

onShow(() => {
  refreshUser()
  refreshPath()
})

function refreshUser() {
  const latest = uni.getStorageSync('currentUser') || {}
  Object.keys(currentUser).forEach((key) => delete currentUser[key])
  Object.assign(currentUser, latest)
}

function refreshPath() {
  const pages = getCurrentPages()
  const current = pages[pages.length - 1]
  currentPath.value = current ? `/${current.route}` : ''
}

function navigate(url) {
  if (url === currentPath.value) {
    return
  }
  uni.reLaunch({ url })
}

function goDashboard() {
  const target = roleHomeMap[currentUser.role] || '/pages/dashboard/index'
  uni.reLaunch({ url: target })
}

function goProfile() {
  uni.reLaunch({ url: '/pages/profile/index' })
}

function logout() {
  uni.removeStorageSync('token')
  uni.removeStorageSync('currentUser')
  uni.reLaunch({ url: '/pages/auth/login' })
}
</script>
