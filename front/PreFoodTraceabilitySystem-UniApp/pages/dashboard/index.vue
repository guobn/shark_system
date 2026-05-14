<template>
  <AppShell>
    <view class="page dashboard-page">
      <view class="dashboard-board">
        <view class="dashboard-head">
          <view class="dashboard-title">{{ pageTitle }}</view>
          <view class="dashboard-user">当前账号：{{ currentUser.account || '-' }}</view>
        </view>

        <view class="dashboard-summary">
          <view class="dashboard-summary-item">
            <view class="dashboard-summary-label">当前角色</view>
            <view class="dashboard-summary-value">{{ roleText }}</view>
          </view>
          <view class="dashboard-summary-item">
            <view class="dashboard-summary-label">可用模块</view>
            <view class="dashboard-summary-value">{{ visibleMenus.length }}</view>
          </view>
          <view class="dashboard-summary-item">
            <view class="dashboard-summary-label">系统状态</view>
            <view class="dashboard-summary-value">正常</view>
          </view>
        </view>

        <view class="dashboard-grid">
          <view v-for="item in visibleMenus" :key="item.url" class="dashboard-card" @click="navigate(item.url)">
            <view class="dashboard-card-title">{{ item.label }}</view>
            <view class="dashboard-card-text">进入{{ item.label }}模块，查看和处理当前业务数据。</view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { computed, reactive } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { menuList, roleMap } from '../../utils/navigation'

const currentUser = reactive(uni.getStorageSync('currentUser') || {})

const roleText = computed(() => roleMap[currentUser.role] || '-')
const visibleMenus = computed(() => {
  return menuList.filter((item) => item.roles.includes(currentUser.role) && item.url !== '/pages/dashboard/index')
})

const pageTitle = computed(() => {
  const map = {
    1: '管理员首页',
    2: '消费者首页',
    3: '原料商首页',
    4: '生产商首页',
    5: '物流商首页',
    6: '销售商首页'
  }
  return map[currentUser.role] || '系统首页'
})

function navigate(url) {
  uni.reLaunch({ url })
}
</script>

<style lang="scss">
.dashboard-board {
  padding: 8rpx 0;
}

.dashboard-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 24rpx;
}

.dashboard-title {
  color: #27201d;
  font-size: 34rpx;
  font-weight: 700;
}

.dashboard-user {
  color: #746964;
  font-size: 24rpx;
}

.dashboard-summary {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 18rpx;
  margin-bottom: 24rpx;
}

.dashboard-summary-item {
  padding: 28rpx 24rpx;
  background: #fff;
  border-radius: 18rpx;
  box-shadow: 0 10rpx 24rpx rgba(74, 57, 47, 0.06);
}

.dashboard-summary-label {
  color: #8a7d76;
  font-size: 22rpx;
}

.dashboard-summary-value {
  margin-top: 10rpx;
  color: #ef6b2d;
  font-size: 34rpx;
  font-weight: 700;
}

.dashboard-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 18rpx;
}

.dashboard-card {
  padding: 28rpx 24rpx;
  background: #fff;
  border-radius: 18rpx;
  box-shadow: 0 10rpx 24rpx rgba(74, 57, 47, 0.06);
}

.dashboard-card-title {
  color: #27201d;
  font-size: 28rpx;
  font-weight: 700;
}

.dashboard-card-text {
  margin-top: 10rpx;
  color: #7c7069;
  font-size: 23rpx;
  line-height: 1.8;
}
</style>
