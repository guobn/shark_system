<template>
  <AppShell>
    <view class="page sales-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">销售订单信息</view>
          <view class="toolbar-title__sub">处理销售订单，并执行确认、发货和查看详情等操作</view>
        </view>

        <view class="toolbar-panel">
          <view class="toolbar-filter">
            <view class="toolbar-label">订单检索</view>
            <input
              v-model="keyword"
              class="toolbar-input"
              placeholder="请输入订单号 / 商品批次 / 商品名称"
            />
          </view>
          <view class="toolbar-actions">
            <button class="toolbar-btn toolbar-btn--primary" @click="applyFilter">查询</button>
            <button class="toolbar-btn toolbar-btn--ghost" @click="resetKeyword">清空</button>
          </view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="table-panel">
          <view class="table-head producer-sales-table">
            <view>序号</view>
            <view>订单号</view>
            <view>商品信息</view>
            <view>数量</view>
            <view>状态</view>
            <view class="ops-head">操作</view>
          </view>

          <view v-if="displayOrders.length === 0" class="table-row producer-sales-table">
            <view>-</view>
            <view class="table-cell--strong">暂无销售订单</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="(item, index) in displayOrders" :key="item.id" class="table-row producer-sales-table">
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.orderNumber }}</view>
            <view>{{ item.productionBatchNumber }} / {{ item.productName }}</view>
            <view>{{ item.orderQuantity }}</view>
            <view>{{ getSalesOrderStatusText(item.status) }}</view>
            <view class="table-ops sales-ops">
              <button class="table-op-btn" @click="openDetail(item)">查看</button>
              <button
                v-if="item.status === 1"
                class="table-op-btn table-op-btn--primary"
                @click="confirmOrder(item.id)"
              >
                确认
              </button>
              <button
                v-if="item.status === 2"
                class="table-op-btn table-op-btn--primary"
                @click="openShip(item)"
              >
                发货
              </button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { computed, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getSalesOrderStatusText } from '../../utils/sales'

const orders = ref([])
const keyword = ref('')
const filterKeyword = ref('')

const displayOrders = computed(() => {
  const value = filterKeyword.value.trim()
  if (!value) return orders.value
  return orders.value.filter((item) =>
    item.orderNumber?.includes(value) ||
    item.productionBatchNumber?.includes(value) ||
    item.productName?.includes(value))
})

onShow(() => {
  loadOrders()
})

async function loadOrders() {
  try {
    orders.value = await request({ url: '/sellerprocurement/producer-orders' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载订单失败', icon: 'none' })
  }
}

function applyFilter() {
  filterKeyword.value = keyword.value.trim()
}

function resetKeyword() {
  keyword.value = ''
  filterKeyword.value = ''
}

async function confirmOrder(id) {
  try {
    await request({ url: `/sellerprocurement/orders/${id}/confirm`, method: 'POST' })
    uni.showToast({ title: '确认成功', icon: 'success' })
    loadOrders()
  } catch (error) {
    uni.showToast({ title: error?.message || '确认失败', icon: 'none' })
  }
}

function openDetail(item) {
  const query = [
    `id=${encodeURIComponent(item.id || '')}`,
    `orderNumber=${encodeURIComponent(item.orderNumber || '')}`,
    `sellerAccount=${encodeURIComponent(item.sellerAccount || '')}`,
    `productionBatchNumber=${encodeURIComponent(item.productionBatchNumber || '')}`,
    `productName=${encodeURIComponent(item.productName || '')}`,
    `orderQuantity=${encodeURIComponent(item.orderQuantity ?? '')}`,
    `expectedDeliveryDate=${encodeURIComponent(item.expectedDeliveryDate || '')}`,
    `transportRequirement=${encodeURIComponent(item.transportRequirement || '')}`,
    `status=${encodeURIComponent(item.status ?? '')}`,
    `createdAt=${encodeURIComponent(item.createdAt || '')}`
  ].join('&')

  uni.navigateTo({ url: `/pages/producer/sales-order-detail?${query}` })
}

function openShip(item) {
  const query = [
    `id=${encodeURIComponent(item.id || '')}`,
    `orderNumber=${encodeURIComponent(item.orderNumber || '')}`,
    `productionBatchNumber=${encodeURIComponent(item.productionBatchNumber || '')}`,
    `productName=${encodeURIComponent(item.productName || '')}`,
    `orderQuantity=${encodeURIComponent(item.orderQuantity ?? '')}`
  ].join('&')

  uni.navigateTo({ url: `/pages/producer/sales-order-ship?${query}` })
}
</script>

<style lang="scss">
.sales-page {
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

.toolbar-panel {
  margin-top: 34rpx;
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24rpx;
}

.toolbar-filter {
  flex: 1;
  min-width: 0;
}

.toolbar-label {
  margin-bottom: 14rpx;
  color: #3f3f46;
  font-size: 28rpx;
  font-weight: 600;
}

.toolbar-input {
  width: 100%;
  height: 76rpx;
  padding: 0 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
}

.toolbar-actions {
  display: flex;
  align-items: center;
  gap: 16rpx;
}

.toolbar-btn {
  min-width: 148rpx;
  height: 76rpx;
  line-height: 76rpx;
  padding: 0 24rpx;
  border-radius: 10rpx;
  font-size: 28rpx;
  font-weight: 600;
}

.toolbar-btn--primary {
  background: #f97316;
  color: #ffffff;
}

.toolbar-btn--ghost {
  border: 2rpx solid #d4d4d8;
  background: #ffffff;
  color: #52525b;
}

.business-card--table {
  overflow: hidden;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.producer-sales-table {
  grid-template-columns: 0.5fr 1.3fr 2fr 0.8fr 0.8fr 1.35fr;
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

.sales-ops {
  justify-content: center;
  gap: 10rpx;
  flex-wrap: nowrap;
  width: fit-content;
  justify-self: center;
}

.ops-head {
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

.table-op-btn--primary {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}

@media screen and (max-width: 960px) {
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .toolbar-panel {
    flex-direction: column;
    align-items: stretch;
  }

  .toolbar-actions {
    width: 100%;
  }

  .toolbar-btn {
    flex: 1;
    min-width: 0;
  }

  .business-card--table {
    overflow-x: auto;
  }

  .producer-sales-table {
    min-width: 1100rpx;
  }
}
</style>
