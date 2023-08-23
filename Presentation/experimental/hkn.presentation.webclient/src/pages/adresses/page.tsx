import { useState } from "react";
import AutoComplete from "../../controls/inputs/AutoComplete";

export default function Page() {
  const [error, setError] = useState<string | undefined>(undefined);

  return (
    <>
    <div className='flex flex-col gap-4'>
      {error}
      <AutoComplete />
    </div>
    </>
  )
}