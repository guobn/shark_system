<template>
  <AppShell>
    <view class="page orders-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">采购订单</view>
          <view class="toolbar-title__sub">查看采购订单状态，并在发货完成后确认收货</view>
        </view>

        <view class="toolbar-panel">
          <view class="toolbar-filter">
            <view class="toolbar-label">订单检索</view>
            <input
              v-model="query.keyword"
              class="toolbar-input"
              placeholder="请输入订单号 / 供应商 / 原料批次号 / 原料名称 / 状态"
            />
          </view>
          <view class="toolbar-actions">
            <button class="toolbar-btn toolbar-btn--primary" @click="applyQuery">查询</button>
            <button class="toolbar-btn toolbar-btn--ghost" @click="clearQuery">清空</button>
          </view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="table-panel">
          <view class="table-head producer-order-table">
            <view>订单号</view>
            <view>供应商</view>
            <view>原料信息</view>
            <view>数量</view>
            <view>交付日期</view>
            <view>状态</view>
            <view class="ops-head">操作</view>
          </view>

          <view v-if="displayOrders.length === 0" class="table-row producer-order-table">
            <view class="table-cell--strong">暂无采购订单</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="item in displayOrders" :key="item.id" class="table-row producer-order-table">
            <view class="table-cell--strong">{{ item.orderNumber }}</view>
            <view>{{ item.supplierName }}</view>
            <view>{{ item.rawMaterialBatchNumber }} / {{ item.rawMaterialName }} / {{ item.rawMaterialSpecification || '-' }}</view>
            <view>{{ item.orderQuantity }}</view>
            <view>{{ formatDate(item.expectedDeliveryDate) }}</view>
            <view>{{ getPurchaseOrderStatusText(item.status) }}</view>
            <view class="table-ops table-ops--single">
              <button
                v-if="item.status === 3"
                class="table-op-btn table-op-btn--primary"
                @click="receiveOrder(item.id)"
              >
                收货
              </button>
              <button v-else class="table-op-btn" @click="previewOrder(item)">
                查看
              </button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onShow } from '@dcloudio/uni-app'
import { computed, reactive, ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getPurchaseOrderStatusText } from '../../utils/purchase'

const orders = ref([])
const query = reactive({ keyword: '' })
const appliedKeyword = ref('')

const displayOrders = computed(() => {
  const keyword = appliedKeyword.value.trim().toLowerCase()
  if (!keyword) {
    return orders.value
  }

  return orders.value.filter((item) =>
    String(item.orderNumber || '').toLowerCase().includes(keyword) ||
    String(item.supplierName || '').toLowerCase().includes(keyword) ||
    String(item.rawMaterialBatchNumber || '').toLowerCase().includes(keyword) ||
    String(item.rawMaterialName || '').toLowerCase().includes(keyword) ||
    String(item.rawMaterialSpecification || '').toLowerCase().includes(keyword) ||
    String(getPurchaseOrderStatusText(item.status) || '').toLowerCase().includes(keyword))
})

onShow(() => {
  loadOrders()
})

async function loadOrders() {
  try {
    orders.value = await request({ url: '/producerprocurement/orders' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载订单失败', icon: 'none' })
  }
}

function applyQuery() {
  appliedKeyword.value = query.keyword
}

function clearQuery() {
  query.keyword = ''
  appliedKeyword.value = ''
}

async function receiveOrder(id) {
  try {
    await request({ url: `/producerprocurement/orders/${id}/receive`, method: 'POST' })
    uni.showToast({ title: '收货成功', icon: 'success' })
    loadOrders()
  } catch (error) {
    uni.showToast({ title: error?.message || '收货失败', icon: 'none' })
  }
}

function previewOrder(item) {
  uni.navigateTo({ url: `/pages/producer/purchase-order-detail?id=${encodeURIComponent(item.id)}` })
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : '-'
}
</script>

<style lang="scss">
.orders-page {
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
  flex-wrap: wrap;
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
  padding: 34rpx 0 0;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.producer-order-table {
  grid-template-columns: 1.2fr 1fr 1.8fr 0.8fr 1fr 0.8fr 0.8fr;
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

.table-ops--single {
  justify-content: center;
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

  .producer-order-table {
    min-width: 1040rpx;
  }
}
</style>
