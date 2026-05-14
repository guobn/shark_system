<template>
  <AppShell>
    <view class="page shipments-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">物流记录</view>
          <view class="toolbar-title__sub">查看原料商已创建的全部发货与物流状态信息</view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="table-panel">
          <view class="table-head supplier-shipment-table">
            <view>订单号</view>
            <view>物流单号</view>
            <view>车辆信息</view>
            <view>司机名称</view>
            <view>联系电话</view>
            <view>批次</view>
            <view>数量</view>
            <view>状态</view>
          </view>

          <view v-if="shipments.length === 0" class="table-row supplier-shipment-table">
            <view class="table-cell--strong">暂无物流记录</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="item in shipments" :key="item.id" class="table-row supplier-shipment-table">
            <view class="table-cell--strong">{{ item.orderNumber }}</view>
            <view>{{ item.logisticsNumber }}</view>
            <view>{{ item.vehicleInfo }}</view>
            <view>{{ item.driverName || '-' }}</view>
            <view>{{ item.contactPhone || '-' }}</view>
            <view>{{ item.rawMaterialBatchNumber }}</view>
            <view>{{ item.quantity }}</view>
            <view>{{ getShipmentStatusText(item.status) }}</view>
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
import { getShipmentStatusText } from '../../utils/shipment'

const shipments = ref([])

onShow(() => {
  loadShipments()
})

async function loadShipments() {
  try {
    shipments.value = await request({ url: '/producerprocurement/shipments' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载物流失败', icon: 'none' })
  }
}
</script>

<style lang="scss">
.shipments-page {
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

.supplier-shipment-table {
  grid-template-columns: 1.2fr 1.2fr 1.2fr 0.9fr 1fr 1fr 0.8fr 0.8fr;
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

@media screen and (max-width: 960px) {
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .business-card--table {
    overflow-x: auto;
  }

  .supplier-shipment-table {
    min-width: 1240rpx;
  }
}
</style>
