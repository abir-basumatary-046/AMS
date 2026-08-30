import { useEffect, useState } from 'react'
import { api } from '../services/api'
import { Asset } from '../types/asset.types'

export function useAssets() {
  const [data, setData] = useState<Asset[] | undefined>(undefined)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<any>(null)

  const fetchAll = async () => {
    setLoading(true)
    setError(null)
    try {
      const r = await api.get('/assets')
      setData(r)
    } catch (e) {
      setError(e)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    fetchAll()
  }, [])

  const create = async (payload: Partial<Asset>) => {
    await api.post('/assets', payload)
    await fetchAll()
  }

  const remove = async (id: number) => {
    await api.delete(`/assets/${id}`)
    await fetchAll()
  }

  const assign = async (assetId: number, body: { employeeId: number; notes?: string }) => {
    await api.post(`/assets/${assetId}/assign`, body)
    await fetchAll()
  }

  const ret = async (assetId: number, body?: { notes?: string }) => {
    await api.post(`/assets/${assetId}/return`, body || {})
    await fetchAll()
  }

  return { data, loading, error, create, remove, assign, ret }
}
