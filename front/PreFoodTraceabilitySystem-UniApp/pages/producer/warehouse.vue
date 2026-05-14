<template>
  <AppShell>
    <view class="page warehouse-page">
      <view class="warehouse-card warehouse-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">原料仓库信息</view>
          <view class="toolbar-title__sub">查看生产商已入库的原料库存信息</view>
        </view>

        <view class="toolbar-panel">
          <view class="toolbar-filter">
            <view class="toolbar-label">仓库检索</view>
            <input
              v-model="keyword"
              class="toolbar-input"
              placeholder="请输入批次号 / 原料名称"
            />
          </view>
          <view class="toolbar-actions">
            <button class="toolbar-btn toolbar-btn--primary" @click="applyFilter">查询</button>
            <button class="toolbar-btn toolbar-btn--ghost" @click="resetKeyword">清空</button>
          </view>
        </view>
      </view>

      <view class="warehouse-card warehouse-card--table">
        <view class="table-panel">
          <view class="table-head producer-warehouse-table">
            <view>序号</view>
            <view>批次号</view>
            <view>原料名称</view>
            <view>分类</view>
            <view>数量</view>
            <view>状态</view>
            <view>入库时间</view>
            <view class="ops-head">操作</view>
          </view>

          <view v-if="displayItems.length === 0" class="table-row producer-warehouse-table">
            <view>-</view>
            <view class="table-cell--strong">暂无原料库存</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view
            v-for="(item, index) in displayItems"
            :key="item.id"
            class="table-row producer-warehouse-table"
          >
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.batchNumber }}</view>
            <view>{{ item.name }}</view>
            <view>{{ item.category }}</view>
            <view>{{ item.quantity }}</view>
            <view>{{ getRawMaterialStatusText(item.status) }}</view>
            <view>{{ formatDate(item.receivedAt) }}</view>
            <view class="table-ops">
              <button class="table-op-btn table-op-btn--primary" @click="showDetail(item)">查看</button>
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
import { getRawMaterialStatusText } from '../../utils/rawMaterial'

const items = ref([])
const keyword = ref('')
const filterKeyword = ref('')

const displayItems = computed(() => {
  const value = filterKeyword.value.trim()
  if (!value) return items.value
  return items.value.filter((item) =>
    item.batchNumber?.includes(value) ||
    item.name?.includes(value) ||
    item.variety?.includes(value))
})

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = await request({ url: '/producerwarehouse/raw-materials' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载仓库失败', icon: 'none' })
  }
}

function applyFilter() {
  filterKeyword.value = keyword.value.trim()
}

function resetKeyword() {
  keyword.value = ''
  filterKeyword.value = ''
}

function showDetail(item) {
  uni.navigateTo({ url: `/pages/producer/warehouse-detail?id=${item.id}` })
}

function formatDate(value) {
  return value ? value.replace('T', ' ').slice(0, 19) : '-'
}
</script>

<style lang="scss">
.warehouse-page {
  padding: 12rpx 0 40rpx;
}

.warehouse-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.warehouse-card + .warehouse-card {
  margin-top: 24rpx;
}

.warehouse-card--toolbar {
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

.warehouse-card--table {
  overflow: hidden;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.producer-warehouse-table {
  grid-template-columns: 0.5fr 1.2fr 1.2fr 1fr 0.8fr 0.9fr 1.2fr 0.9fr;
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

.table-ops {
  justify-content: center;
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
  .warehouse-card--toolbar {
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

  .warehouse-card--table {
    overflow-x: auto;
  }

  .producer-warehouse-table {
    min-width: 1120rpx;
  }
}
</style>
