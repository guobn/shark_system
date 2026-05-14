<template>
  <AppShell>
    <view class="page orders-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">采购订单</view>
          <view class="toolbar-title__sub">查看商品采购订单状态，并在发货完成后确认收货</view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="table-panel">
          <view class="table-head seller-order-table">
            <view>订单号</view>
            <view>生产商</view>
            <view>商品信息</view>
            <view>数量</view>
            <view>交付日期</view>
            <view>状态</view>
            <view class="ops-head">操作</view>
          </view>

          <view v-if="orders.length === 0" class="table-row seller-order-table">
            <view class="table-cell--strong">暂无采购订单</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="item in orders" :key="item.id" class="table-row seller-order-table">
            <view class="table-cell--strong">{{ item.orderNumber }}</view>
            <view>{{ item.producerName }}</view>
            <view>{{ item.productionBatchNumber }} / {{ item.productName }}</view>
            <view>{{ item.orderQuantity }}</view>
            <view>{{ formatDate(item.expectedDeliveryDate) }}</view>
            <view>{{ getSalesOrderStatusText(item.status) }}</view>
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
import { ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getSalesOrderStatusText } from '../../utils/sales'

const orders = ref([])

onShow(() => {
  loadOrders()
})

async function loadOrders() {
  try {
    orders.value = await request({ url: '/sellerprocurement/orders' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载订单失败', icon: 'none' })
  }
}

async function receiveOrder(id) {
  try {
    await request({ url: `/sellerprocurement/orders/${id}/receive`, method: 'POST' })
    uni.showToast({ title: '收货成功', icon: 'success' })
    loadOrders()
  } catch (error) {
    uni.showToast({ title: error?.message || '收货失败', icon: 'none' })
  }
}

function previewOrder(item) {
  uni.navigateTo({ url: `/pages/seller/purchase-order-detail?id=${item.id}` })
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

.business-card--table {
  overflow: hidden;
  padding: 34rpx 0 0;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.seller-order-table {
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

  .business-card--table {
    overflow-x: auto;
  }

  .seller-order-table {
    min-width: 1040rpx;
  }
}
</style>
