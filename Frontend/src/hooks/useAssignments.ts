import { useEffect, useState } from 'react'
import { api } from '../services/api'
import { Assignment } from '../types/assignment.types'

export function useAssignments() {
  const [data, setData] = useState<Assignment[] | undefined>(undefined)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<any>(null)

  const fetchAll = async () => {
    setLoading(true)
    setError(null)
    try {
      const r = await api.get('/assetassignments')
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

  return { data, loading, error, refresh: fetchAll }
}
