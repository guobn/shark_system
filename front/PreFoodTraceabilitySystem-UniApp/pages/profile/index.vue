<template>
  <AppShell>
    <view class="page">
      <view class="card">
        <view class="page-title">个人中心</view>
      </view>

      <view class="table-panel profile-panel">
        <view class="profile-head">
          <view>
            <view class="profile-name">{{ currentUser.displayName || currentUser.account || '-' }}</view>
            <view class="profile-role">当前角色：{{ roleText }}</view>
          </view>
          <view class="profile-badge">账号信息</view>
        </view>

        <view class="profile-grid">
          <view class="profile-item">
            <view class="profile-label">登录账号</view>
            <view class="profile-value">{{ currentUser.account || '-' }}</view>
          </view>
          <view class="profile-item">
            <view class="profile-label">显示名称</view>
            <view class="profile-value">{{ currentUser.displayName || '-' }}</view>
          </view>
          <view class="profile-item">
            <view class="profile-label">角色类型</view>
            <view class="profile-value">{{ roleText }}</view>
          </view>
          <view class="profile-item">
            <view class="profile-label">登录状态</view>
            <view class="profile-value">已登录</view>
          </view>
        </view>

        <view class="profile-tip">
          这里后续可以继续扩展头像、资料编辑、企业认证信息和角色专属信息维护功能。
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { computed, reactive } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { roleMap } from '../../utils/navigation'

const currentUser = reactive(uni.getStorageSync('currentUser') || {})
const roleText = computed(() => roleMap[currentUser.role] || '-')
</script>

<style lang="scss">
.profile-panel {
  padding: 30rpx;
}

.profile-head {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 18rpx;
  margin-bottom: 26rpx;
}

.profile-name {
  color: #231d1a;
  font-size: 34rpx;
  font-weight: 700;
}

.profile-role {
  margin-top: 10rpx;
  color: #7d7068;
  font-size: 24rpx;
}

.profile-badge {
  padding: 12rpx 18rpx;
  background: #fff3ea;
  color: #ef6b2d;
  border-radius: 999rpx;
  font-size: 22rpx;
  font-weight: 700;
}

.profile-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 18rpx;
}

.profile-item {
  padding: 24rpx 22rpx;
  background: #faf8f7;
  border-radius: 16rpx;
}

.profile-label {
  color: #8a7d76;
  font-size: 22rpx;
}

.profile-value {
  margin-top: 12rpx;
  color: #27201d;
  font-size: 28rpx;
  font-weight: 700;
}

.profile-tip {
  margin-top: 24rpx;
  color: #7f746d;
  font-size: 24rpx;
  line-height: 1.8;
}
</style>
