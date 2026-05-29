import { useState } from 'react'
import axios from 'axios'

export default function Contact() {
  const [form, setForm] = useState({
    name: '',
    email: '',
    message: ''
  })

  const submitForm = async (e) => {
    e.preventDefault()

    await axios.post('http://localhost:5000/contact', form)

    alert('Message Sent')
  }

  return (
    <div className="min-h-screen flex justify-center items-center">
      <form onSubmit={submitForm} className="bg-slate-800 p-10 rounded-2xl w-full max-w-lg">
        <h1 className="text-4xl font-bold mb-6">Contact Us</h1>

        <input
          type="text"
          placeholder="Name"
          className="w-full p-3 mb-4 rounded text-black"
          onChange={(e) => setForm({ ...form, name: e.target.value })}
        />

        <input
          type="email"
          placeholder="Email"
          className="w-full p-3 mb-4 rounded text-black"
          onChange={(e) => setForm({ ...form, email: e.target.value })}
        />

        <textarea
          placeholder="Message"
          className="w-full p-3 mb-4 rounded text-black"
          onChange={(e) => setForm({ ...form, message: e.target.value })}
        />

        <button className="bg-blue-600 px-6 py-3 rounded-xl w-full">
          Send Message
        </button>
      </form>
    </div>
  )
    }
