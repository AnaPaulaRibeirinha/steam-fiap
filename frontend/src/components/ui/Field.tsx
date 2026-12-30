import { useState } from 'react'
import { Eye, EyeOff, type LucideIcon } from 'lucide-react'
import type { ComponentProps } from 'react'

type Props = ComponentProps<'input'> & {
  label: string
  icon: LucideIcon
  error?: string
}

export function Field({ label, icon: Icon, error, type, ...input }: Props) {
  const [visible, setVisible] = useState(false)
  const errorId = input.name + '-error'
  return (
    <div>
      <label htmlFor={input.name}>{label}</label>
      <div className="control" data-invalid={!!error}>
        <Icon size={18} aria-hidden />
        <input {...input} id={input.name} type={visible ? 'text' : type} required
          aria-invalid={!!error} aria-describedby={error ? errorId : undefined} />
        {type === 'password' && (
          <button type="button" className="eye" onClick={() => setVisible(!visible)}
            aria-label={(visible ? 'Ocultar ' : 'Mostrar ') + label.toLowerCase()}>
            {visible ? <EyeOff size={19} /> : <Eye size={19} />}
          </button>
        )}
      </div>
      {error && <p id={errorId} role="alert" className="error">{error}</p>}
    </div>
  )
}
