<template>
  <AppShell>
    <view class="page product-list-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">产品列表</view>
          <view class="toolbar-title__sub">查看产品批次基础信息，并支持进入详情页面查看完整内容。</view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="section-title">产品批次列表</view>
        <view class="table-panel">
          <view class="table-head admin-product-table">
            <view>序号</view>
            <view>生产批次</view>
            <view>产品名称</view>
            <view>产品规格</view>
            <view>生产商账户</view>
            <view>生产数量</view>
            <view>生产日期</view>
            <view>状态</view>
            <view class="admin-product-table__ops-head">操作</view>
          </view>

          <view v-if="items.length === 0" class="table-row admin-product-table">
            <view>-</view>
            <view class="table-cell--strong">暂无数据</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="(item, index) in items" :key="item.id" class="table-row admin-product-table">
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.productionBatchNumber }}</view>
            <view>{{ item.productName }}</view>
            <view>{{ item.productSpecification }}</view>
            <view>{{ item.producerAccount }}</view>
            <view>{{ item.productionQuantity }}</view>
            <view>{{ formatDate(item.productionDate) }}</view>
            <view>{{ getProductStatusText(item.status) }}</view>
            <view class="table-ops">
              <button class="table-op-btn" @click="goDetail(item.id, 'list')">查看</button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onShow } from '@dcloudio/uni-app'
import { ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getProductStatusText } from '../../utils/product'

const items = ref([])

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = (await request({ url: '/adminproduction/products' })) || []
  } catch (error) {
    uni.showToast({ title: error?.message || '加载产品列表失败', icon: 'none' })
  }
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : '-'
}

function goDetail(id, from) {
  uni.navigateTo({ url: `/pages/admin/product-detail?id=${id}&from=${from}` })
}
</script>

<style lang="scss" scoped>
.product-list-page {
  padding: 12rpx 0 40rpx;
}

.business-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.business-card + .business-card {
  margin-top: 24rpx;
}

.business-card--toolbar {
  padding: 42rpx 46rpx 36rpx;
}

.toolbar-title__main {
  color: #18181b;
  font-size: 38rpx;
  font-weight: 700;
}

.toolbar-title__sub {
  margin-top: 10rpx;
  color: #71717a;
  font-size: 24rpx;
}

.business-card--table {
  overflow: hidden;
  padding: 34rpx 0 0;
}

.section-title {
  padding: 0 36rpx 26rpx;
  color: #18181b;
  font-size: 32rpx;
  font-weight: 700;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.admin-product-table {
  grid-template-columns: 0.5fr 1.15fr 1fr 0.95fr 1fr 0.8fr 0.95fr 0.9fr 0.8fr;
}

.table-head,
.table-row {
  padding-left: 26rpx;
  padding-right: 26rpx;
}

.table-head {
  background: #fcfcfd;
}

.table-row {
  min-height: 100rpx;
}

.admin-product-table__ops-head {
  justify-self: center;
}

.table-op-btn {
  min-width: 96rpx;
  height: 58rpx;
  line-height: 58rpx;
  padding: 0 16rpx;
  border-radius: 12rpx;
  font-size: 24rpx;
  text-align: center;
  margin: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

@media screen and (max-width: 960px) {
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .business-card--table {
    overflow-x: auto;
  }

  .admin-product-table {
    min-width: 1280rpx;
  }
}
</style>
