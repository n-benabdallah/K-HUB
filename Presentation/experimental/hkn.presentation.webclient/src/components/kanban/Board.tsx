interface IProps {
  title: string;
  children: React.ReactNode;
}

export default function Board(props: IProps) {
  return (
    <>
      <div className='border rounded-lg border-gray-200 min-h-[20rem] flex flex-col'>
        <div className='bg-gray-200 px-2 py-1'>
          <h1 className='text-gray-700 tracking-wide font-bold'>{props.title}</h1>
        </div>
        <div className='p-2 h-full flex-1 overflow-x-auto'>
          {props.children}
        </div>
      </div>
    </>
  )
}