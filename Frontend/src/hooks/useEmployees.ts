import { useEffect, useState } from 'react'
import { api } from '../services/api'
import { Employee } from '../types/employee.types'

type UseEmployeesResult = {
  data: Employee[] | undefined
  loading: boolean
  error: any
  create: (payload: Partial<Employee>) => Promise<void>
  remove: (id: number) => Promise<void>
}

export function useEmployees(): UseEmployeesResult {
  const [data, setData] = useState<Employee[] | undefined>(undefined)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<any>(null)

  const fetchAll = async () => {
    setLoading(true)
    setError(null)
    try {
      const r = await api.get('/employees')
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

  const create = async (payload: Partial<Employee>) => {
    try {
      await api.post('/employees', payload)
      await fetchAll()
    } catch (e) {
      setError(e)
      throw e
    }
  }

  const remove = async (id: number) => {
    try {
      await api.delete(`/employees/${id}`)
      await fetchAll()
    } catch (e) {
      setError(e)
      throw e
    }
  }

  return { data, loading, error, create, remove }
}
