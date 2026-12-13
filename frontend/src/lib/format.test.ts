import assert from 'node:assert/strict'
import { describe, it } from 'node:test'
import {
  formatBytes,
  formatSalary,
  initials,
  isOpenOutcome,
  labelOf,
  outcomeLabel,
} from './format.ts'

describe('formatSalary', () => {
  it('formats a complete salary range', () => {
    assert.equal(formatSalary(100_000, 150_000), '100 000 – 150 000 ₽')
  })

  it('preserves zero as a valid salary value', () => {
    assert.equal(formatSalary(0, 0), '0 – 0 ₽')
    assert.equal(formatSalary(0, null), 'от 0 ₽')
    assert.equal(formatSalary(null, 0), 'до 0 ₽')
  })

  it('shows a placeholder when both values are absent', () => {
    assert.equal(formatSalary(null, undefined), 'Зарплата не указана')
  })
})

describe('formatBytes', () => {
  it('formats bytes and kibibytes', () => {
    assert.equal(formatBytes(0), '0 Б')
    assert.equal(formatBytes(1024), '1.0 КиБ')
  })

  it('returns an empty string when the size is unknown', () => {
    assert.equal(formatBytes(null), '')
    assert.equal(formatBytes(undefined), '')
  })
})

describe('labels and outcomes', () => {
  it('matches labels case-insensitively', () => {
    assert.equal(labelOf({ Open: 'Открыта' }, 'open'), 'Открыта')
  })

  it('treats missing outcomes as active', () => {
    assert.equal(isOpenOutcome(null), true)
    assert.equal(outcomeLabel(null), 'В процессе')
  })

  it('maps known outcome values to Russian labels', () => {
    assert.equal(outcomeLabel('Rejected'), 'Отказ')
    assert.equal(outcomeLabel('Hired'), 'Принят')
  })
})

describe('initials', () => {
  it('uses the first letters of the first and last names', () => {
    assert.equal(initials('Анна Смирнова'), 'АС')
  })

  it('handles empty names safely', () => {
    assert.equal(initials('   '), '?')
  })
})
