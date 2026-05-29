import { motion } from 'framer-motion'

export default function Home() {
  return (
    <div>
      <section className="min-h-screen flex flex-col justify-center items-center text-center p-10">
        <motion.h1
          initial={{ opacity: 0, y: -50 }}
          animate={{ opacity: 1, y: 0 }}
          className="text-6xl font-bold"
        >
          Botswana Digital Agency
        </motion.h1>

        <p className="mt-6 text-xl max-w-2xl text-gray-300">
          Professional website development, branding, mobile apps and digital solutions.
        </p>

        <button className="mt-8 bg-blue-600 px-6 py-3 rounded-xl hover:bg-blue-700">
          Get Started
        </button>
      </section>

      <section className="p-20 bg-slate-900">
        <h2 className="text-4xl font-bold mb-10 text-center">Our Services</h2>

        <div className="grid md:grid-cols-3 gap-10">
          <div className="bg-slate-800 p-8 rounded-2xl">
            <h3 className="text-2xl font-bold mb-4">Web Development</h3>
            <p>Modern business websites and platforms.</p>
          </div>

          <div className="bg-slate-800 p-8 rounded-2xl">
            <h3 className="text-2xl font-bold mb-4">Mobile Apps</h3>
            <p>Android and iOS app solutions.</p>
          </div>

          <div className="bg-slate-800 p-8 rounded-2xl">
            <h3 className="text-2xl font-bold mb-4">SEO & Marketing</h3>
            <p>Grow your business online.</p>
          </div>
        </div>
      </section>
    </div>
  )
}
