<template>
  <AppShell>
    <view class="page stock-page">
      <view class="stock-card stock-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">成品库存</view>
          <view class="toolbar-title__sub">查看生产完成后形成的成品库存信息</view>
        </view>
      </view>

      <view class="stock-card stock-card--table">
        <view class="table-panel">
          <view class="table-head production-stock-table">
            <view>序号</view>
            <view>生产批次</view>
            <view>商品名称</view>
            <view>规格</view>
            <view>数量</view>
            <view>原料来源</view>
            <view>入库时间</view>
          </view>

          <view v-if="items.length === 0" class="table-row production-stock-table">
            <view>-</view>
            <view class="table-cell--strong">暂无成品库存</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="(item, index) in items" :key="item.id" class="table-row production-stock-table">
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.productionBatchNumber }}</view>
            <view>{{ item.productName }}</view>
            <view>{{ item.productSpecification }}</view>
            <view>{{ item.quantity }}</view>
            <view>{{ item.sourceRawMaterialBatchNumber }}</view>
            <view>{{ formatDate(item.inboundTime) }}</view>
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

const items = ref([])

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = await request({ url: '/production/stocks' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载成品库存失败', icon: 'none' })
  }
}

function formatDate(value) {
  return value ? value.replace('T', ' ').slice(0, 19) : '-'
}
</script>

<style lang="scss">
.stock-page {
  padding: 12rpx 0 40rpx;
}

.stock-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.stock-card + .stock-card {
  margin-top: 24rpx;
}

.stock-card--toolbar {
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

.stock-card--table {
  overflow: hidden;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.production-stock-table {
  grid-template-columns: 0.5fr 1.2fr 1.1fr 1fr 0.8fr 1.2fr 1.2fr;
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
  .stock-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .stock-card--table {
    overflow-x: auto;
  }

  .production-stock-table {
    min-width: 980rpx;
  }
}
</style>
